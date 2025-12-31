using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Transfer;
using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Core.Interface.Services;
using HR.Shared.Enum;
using HR.Shared.Request.ContactUs;
using HR.Shared.Request.UploadFile;
using HR.Shared.Request.User;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class UserController : ApiBaseController
    {

        private readonly IUserRepository _userRepository;
        private readonly IWebHostEnvironment _webhostenvironment;
        private readonly IAmazonS3 _s3Client;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        private readonly IEmailMessageRepository _emailMessageRepository;
        public UserController(
            IUserRepository userRepository,
             IWebHostEnvironment webhostenvironment,
             IMapper mapper,
             IConfiguration configuration,
                IEmailService emailService,
   IEmailMessageRepository emailMessageRepository
            )
        {
            _userRepository = userRepository;
            _webhostenvironment = webhostenvironment;
            _mapper = mapper;
            _configuration = configuration;
            _emailService = emailService;
            _emailMessageRepository = emailMessageRepository;
            _s3Client = new AmazonS3Client(new BasicAWSCredentials(_configuration["AWS:AccessKey"], _configuration["AWS:SecretKey"]), Amazon.RegionEndpoint.GetBySystemName(_configuration["AWS:Region"]));

        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] UserRequest userRequest)
        {
            try
            {
                User user;
                user = _mapper.Map<User>(userRequest);
                if (user.Id > 0)
                {
                    user = await _userRepository.GetUserById(userRequest.Id);
                    user.Username = userRequest.UserName ?? user.Username;
                    user.ImageUrl = userRequest.ImageUrl ?? user.ImageUrl;
                    user.Email = userRequest.Email ?? user.Email;
                    user.FirstName = userRequest.FirstName ?? user.FirstName;
                    user.LastName = userRequest.LastName ?? user.LastName;
                    user.LanguageId = userRequest.LanguageId ?? user.LanguageId;
                    user.Position = userRequest.Position ?? user.Position;
                    user.PhoneNumber = userRequest.PhoneNumber ?? user.PhoneNumber;
                    await _userRepository.UpdateAsync(user);
                }
                else
                {
                    user.UserStatus = (int)UserStatus.Inactive;
                    user.CreatedBy = UserId;
                    user.CreatedInModule = "HR";
                    user.FirstName = user.FirstName ?? user.LastName ?? user.Username;
                    await _userRepository.AddAsync(user);
                }
                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody] UserFilterRequest? userFilterRequest)
        {
            try
            {
                var response = await _userRepository.GetAll(Convert.ToInt32(UserId), userFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetAccountSetting")]
        public async Task<IActionResult> GetAccountSetting()
        {
            try
            {
                var response = await _userRepository.GetAccountSetting(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetAllRoles")]
        public async Task<IActionResult> GetAllRoles()
        {
            try
            {
                var response = await _userRepository.GetAllRoles();
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById()
        {
            try
            {
                var response = await _userRepository.GetUserById(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetUserForDropDownList")]
        public async Task<IActionResult> GetUserForDropDownList()
        {
            try
            {
                var response = await _userRepository.GetUserForDropDownList(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUser()
        {
            try
            {
                var response = await _userRepository.GetUser(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetUserSecurity")]
        public async Task<IActionResult> GetUserSecurity()
        {
            try
            {
                var response = await _userRepository.GetUserSecurity(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        #region Update Profile Image and Cover Image

        [HttpPost("UpdateProfileImage")]
        public async Task<IActionResult> UpdateProfileImage([FromForm] UploadFileRequest image)
        {
            return await UpdateImage(image, ImageType.Profile);
        }

        [HttpPost("UpdateProfileCoverImage")]
        public async Task<IActionResult> UpdateProfileCoverImage([FromForm] UploadFileRequest image)
        {
            return await UpdateImage(image, ImageType.Cover);
        }

        protected async Task<IActionResult> UpdateImage(UploadFileRequest uploadFileRequest, ImageType imageType)
        {
            User user;
            user = await _userRepository.GetUserById(UserId);
            if (user == null)
            {
                return Ok(new SharedResponse(false, 400, "User not found", null));
            }

            var imageUrl = await UploadImageToS3(uploadFileRequest.Files.FirstOrDefault());
            if (string.IsNullOrEmpty(imageUrl))
            {
                return Ok(new SharedResponse(false, 400, "Image upload failed", null));
            }
            switch (imageType)
            {
                case ImageType.Profile:
                    user.ImageUrl = imageUrl;
                    break;
                case ImageType.Cover:
                    user.ProfileCoverImageUrl = imageUrl;
                    break;
            }

            await _userRepository.UpdateAsync(user);
            return Ok(new SharedResponse(true, 200, "Success"));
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
        #endregion

        [HttpPost("Contact")]
        public async Task<IActionResult> Contact(ContactUsRequest contactus)
        {
            try
            {
                EmailMessage emailMessage = await _emailMessageRepository.GetByIdAsync((int)EmailType.ContactUs);
                EmailModel email = new EmailModel()
                {
                    Receiver = _configuration["ContactUs:Email"],
                    Subject = contactus.Subject,
                    Body = emailMessage.HtmlBody.Replace("{Email}", contactus.Email).Replace("{Firstname}", contactus.FirstName)
                    .Replace("{Lastname}", contactus.LastName).Replace("{Message}", contactus.Message)
                };
                _emailService.SendMail(email);
                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {

                return Ok(new SharedResponse(false, 400, ex.Message,null));
            }
         
        }

    }
}

