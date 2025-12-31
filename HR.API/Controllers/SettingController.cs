using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Transfer;
using AutoMapper;
using Azure;
using Azure.Core;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using HR.Shared.Request.ApprovalCycleManager;
using HR.Shared.Request.SecurityUser;
using HR.Shared.Request.User;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{

    public class SettingController : ApiBaseController
    {

        private readonly ISecurityUserRepository _securityUserRepository;
        private readonly IUserRepository _userRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IAmazonS3 _s3Client;
        private readonly IApprovalCycleManagerRepository _approvalCycleManagerRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public SettingController(
            ISecurityUserRepository securityUserRepository,
            IUserRepository userRepository,
            IWebHostEnvironment webHostEnvironment,
             IConfiguration configuration,
              IMapper mapper,
             IApprovalCycleManagerRepository approvalCycleManagerRepository
            )
        {
            _securityUserRepository = securityUserRepository;
            _userRepository = userRepository;
            _webHostEnvironment = webHostEnvironment;
            _configuration = configuration;
            _mapper = mapper;
            _approvalCycleManagerRepository = approvalCycleManagerRepository;
            _s3Client = new AmazonS3Client(new BasicAWSCredentials(_configuration["AWS:AccessKey"], _configuration["AWS:SecretKey"]), Amazon.RegionEndpoint.GetBySystemName(_configuration["AWS:Region"]));
        }

        [HttpPost("UpdateGeneralAccount")]
        public async Task<IActionResult> UpdateGeneralAccount([FromForm] UserRequest request)
        {
            try
            {
                if (request.Id > 0)
                {
                    if (request.Image != null)
                    {
                        var imageUrl = await UploadImageToS3(request.Image);
                        request.ImageUrl = imageUrl;
                    }

                    var user = await _userRepository.GetUserById(request.Id);
                    if (user != null)
                    {
                        user.Username = request.UserName;
                        user.Email = request.Email;
                        user.PhoneNumber = request.PhoneNumber;
                        user.LanguageId = request.LanguageId;

                        if (!string.IsNullOrEmpty(request.ImageUrl))
                        {
                            user.ImageUrl = request.ImageUrl;
                        }

                        await _userRepository.UpdateAsync(user);
                        return Ok(new SharedResponse(true, 200, "Success"));
                    }
                    else
                    {
                        return Ok(new SharedResponse(false, 404, "User not found", null));
                    }
                }
                else
                {
                    return Ok(new SharedResponse(false, 400, "Invalid user ID", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        protected async Task<string> UploadImageToS3(IFormFile file)
        {
            try
            {
                var bucketName = _configuration["S3Bucket:BucketName"];
                var allowedExtensions = new HashSet<string> { ".jpg", ".jpeg", ".png" };

                if (file != null)
                {
                    var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        throw new InvalidOperationException($"File extension {fileExtension} is not allowed.");
                    }

                    var fileName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{DateTime.Now:yyyyMMddHHmmssffff}{fileExtension}";
                    var basePath = $"UserImages/{fileName}".Replace("\\", "/");

                    using (var fileStream = file.OpenReadStream())
                    {
                        var uploadRequest = new TransferUtilityUploadRequest
                        {
                            InputStream = fileStream,
                            BucketName = bucketName,
                            Key = basePath,
                            CannedACL = S3CannedACL.PublicRead
                        };

                        var fileTransferUtility = new TransferUtility(_s3Client);
                        await fileTransferUtility.UploadAsync(uploadRequest);
                    }

                    return $"https://{bucketName}.s3.{_configuration["AWS:Region"]}.amazonaws.com/{basePath}";
                }
                else
                {
                    throw new InvalidOperationException("Please select a document to upload.");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Image upload failed: {ex.Message}");
            }
        }

        [HttpPost("UpdateSecurityAccount")]
        public async Task<IActionResult> UpdateSecurityAccount([FromBody] SecurityUserRequest request)
        {
            try
            {
                if (request.Id > 0)
                {
                    var existingUser = await _userRepository.GetUserById(request.Id);
                    if (existingUser == null)
                    {
                        return NotFound(new SharedResponse(false, 404, "Existing user not found."));
                    }

                    existingUser.Password = request.NewPassword ?? existingUser.Password;

                    foreach (var question in request.Questions)
                    {
                        var userAnswer = await _securityUserRepository.GetQuestionByUserId(request.Id, question.QuestionId);
                        if (userAnswer != null)
                        {
                            //userAnswer.Question consider as Answer
                            userAnswer.Question = question.Answer ?? userAnswer.Question;
                            userAnswer.CreatedBy = UserId;
                            userAnswer.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                            await _securityUserRepository.UpdateAsync(userAnswer);
                        }
                        else
                        {
                            var newQuestion = new SecurityUsersAnswer
                            {
                                UserId = existingUser.Id,
                                Question = question.Answer,
                                CreatedBy = UserId,
                                CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time")
                            };
                            await _securityUserRepository.AddAsync(newQuestion);
                        }
                    }
                    await _userRepository.UpdateAsync(existingUser);
                }
                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetApprovalCycle")]
        public async Task<IActionResult> GetApprovalCycle([FromBody] string Module)
        {
            try
            {
                var response = await _approvalCycleManagerRepository.GetApprovalCycle(Module);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("CreateApprovalCycle")]
        public async Task<IActionResult> CreateApprovalCycle([FromBody]  ApprovalCycleManagerRequest approvalCycleManagerRequest)
        {
            ApprovalCycleManagers approvalCycleManager;

            if (approvalCycleManagerRequest.Id > 0)
            {
                approvalCycleManager = await _approvalCycleManagerRepository.GetByIdAsync(approvalCycleManagerRequest.Id);
                if (approvalCycleManager == null)
                {
                    return Ok(new SharedResponse(false, 404, "Approval Cycle not found"));
                }

                approvalCycleManager.UpdatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                await _approvalCycleManagerRepository.UpdateAsync(approvalCycleManager);
            }
            else
            {
                approvalCycleManager = _mapper.Map<ApprovalCycleManagers>(approvalCycleManagerRequest);
                approvalCycleManager.CreatedBy = UserId;
                approvalCycleManager.Status = (int)ApprovalCycleStatus.Active;
                approvalCycleManager.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                await _approvalCycleManagerRepository.AddAsync(approvalCycleManager);
            }

            return Ok(new SharedResponse(true, 200, "Success"));
        }

    }
}
