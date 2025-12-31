using Amazon.Runtime;
using Amazon.S3;
using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Core.Interface.Services;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using HR.Shared.Request.Employee;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class EmployeeController : ApiBaseController
    {

        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly IAmazonS3 _s3Client;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IEmailMessageRepository _emailMessageRepository;
        private readonly ISecurityUserRepository _securityUserRepository;
        public EmployeeController(
            IEmployeeRepository employeeRepository,
            IMapper mapper,
            IUserRepository userRepository,
            IConfiguration configuration,
             IEmailService emailService,
            IEmailMessageRepository emailMessageRepository,
             ISecurityUserRepository securityUserRepository
            )
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
            _userRepository = userRepository;
            _configuration = configuration;
            _emailService = emailService;
            _emailMessageRepository = emailMessageRepository;
            _securityUserRepository = securityUserRepository;
            _s3Client = new AmazonS3Client(new BasicAWSCredentials(_configuration["AWS:AccessKey"], _configuration["AWS:SecretKey"]), Amazon.RegionEndpoint.GetBySystemName(_configuration["AWS:Region"]));
        }

        #region Employee 
        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] EmployeeRequest? request)
        {
            try
            {
                Employee employee;
                User user;
                employee = _mapper.Map<Employee>(request);

                if (request.Id > 0)
                {
                    employee = await _employeeRepository.GetByIdAsync(request.Id);
                    if (employee != null)
                    {
                        employee.FirstName = request.FirstName ?? employee.FirstName;
                        employee.LastName = request.LastName ?? employee.LastName;
                        employee.JoinedDate = request.JoinedDate;
                        employee.Email = request.Email ?? employee.Email;
                        employee.Position = request.Position ?? employee.Position;
                        employee.Eductaion = request.Eductaion ?? employee.Eductaion;
                        employee.EndofProbation = request.EndofProbation;
                        employee.JobTitle = request.JobTitle ?? employee.JobTitle;
                        employee.Phone = request.Phone ?? employee.Phone;
                        employee.Region = request.Region ?? employee.Region;
                        employee.NationalId = request.NationalId ?? employee.NationalId;
                        employee.IsActive = request.IsActive;
                        employee.EmergencyContact = request.EmergencyContact ?? employee.EmergencyContact;
                        employee.Address = request.Address ?? employee.Address;
                        employee.DateofBirth = request.DateofBirth ?? employee.DateofBirth;
                        employee.DepartmentId = request.DepartmentId;
                        employee.MartialStatus = request.MartialStatus ?? employee.MartialStatus;
                        employee.EmploymentTypeId = request.EmploymentTypeId;
                        employee.GenderId = request.GenderId;
                        employee.NationalityId = request.NationalityId;
                        employee.ManagerId = request.ManagerId ?? employee.ManagerId;
                        employee.EmployeeId = request.EmployeeId ?? employee.EmployeeId;
                        employee.WorkEmail = request.WorkEmail ?? employee.WorkEmail;
                        employee.WorkExtension = request.WorkExtension ?? employee.WorkExtension;
                        employee.EmployeePhoto = request.EmployeePhoto ?? employee.EmployeePhoto;
                        employee.ModuleId = request.ModuleId ?? employee.ModuleId;
                        employee.RoleId = request.RoleId;
                        employee.ModifiedBy = UserId;
                        employee.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");

                        await _employeeRepository.UpdateAsync(employee);
                    }
                }
                else
                {
                    // Create new user
                    user = new User
                    {
                        Username = request.Email,
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        Email = request.Email,
                        PhoneNumber = request.Phone,
                        DepartmentId = request.DepartmentId,
                        Position = request.Position,
                        UserStatus = (int)UserStatus.Inactive,
                        CreatedBy = UserId,
                        CreatedInModule = "HR",
                        IsNew = true,
                        Password = "Temp#123",
                        RoleId = request.RoleId,
                        ImageUrl = request.EmployeePhoto // Set photo URL
                    };

                    var userResponse = await _userRepository.AddAsync(user);

                    employee.CreatedBy = UserId;
                    employee.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    employee.IsDeleted = false;
                    employee.IsActive = true;
                    employee.EmployeeId = Convert.ToString(userResponse.Id); // Assign the created user's ID to employee

                    var employeeResponse = await _employeeRepository.AddAsync(employee);

                    // Add security questions for the new employee
                    var securityQuestions = new List<SecurityUsersAnswer>
            {
                new SecurityUsersAnswer
                {
                    UserId = userResponse.Id,
                    CreatedBy = UserId,
                    CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                    QuestionId=1,
                    Status=0
                },
                new SecurityUsersAnswer
                {
                    UserId = userResponse.Id,
                    CreatedBy = UserId,
                    CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                    QuestionId=2,
                    Status=0
                }
                    };

                    await _securityUserRepository.AddRangeAsync(securityQuestions);
                    string websiteUrl = Environment.GetEnvironmentVariable("WEBSITE_URL");
                    EmailMessage emailMessage = await _emailMessageRepository.GetByType((int)EmailType.SignUp);
                    EmailModel email = new EmailModel()
                    {
                        Receiver = request.Email,
                        Subject = emailMessage.Subject,
                    };

#if DEBUG
                    string baseUrl = "https://www.myhashboard.tech"; // Debug URL
#else
    string baseUrl = "https://www.myhashboard.tech"; // Release URL
#endif

                    email.Body = emailMessage.HtmlBody
                        .Replace("{URL}", $"{baseUrl}/Auth/ActivateAccount?UserID={userResponse.Id}")
                        .Replace("{name}", $"{request.FirstName} {request.LastName}");

                    _emailService.SendMail(email);
                }


                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }

        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody] EmployeeFilterRequest? employeeFilterRequest)
        {
            try
            {
                var response = await _employeeRepository.GetAll(Convert.ToInt32(UserId), employeeFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        [HttpGet("GetAllForDropdownlist")]
        public async Task<IActionResult> GetAllForDropdownlist()
        {
            try
            {
                var response = await _employeeRepository.GetAllForDropdownlist();
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int EmployeeId)
        {
            try
            {
                var response = await _employeeRepository.GetById(EmployeeId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            try
            {
                var employee = await _employeeRepository.GetByIdAsync(Id);
                if (employee != null)
                {
                    employee.DeletedBy = UserId;
                    employee.IsDeleted = true;
                    employee.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _employeeRepository.UpdateAsync(employee);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "employee not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        #endregion
    }

}
