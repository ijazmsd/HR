using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using HR.Shared.Request.PerformanceReview;
using HR.Shared.Request.PerformanceReviewAnswer;
using HR.Shared.Request.PerformanceReviewEmployee;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class PerformanceReviewController : ApiBaseController
    {

        private readonly IPerformanceReviewRepository _performanceReviewRepository;
        private readonly IMapper _mapper;
        private readonly IPerformanceReviewAnswerRepository _performanceReviewAnswerRepository;
        private readonly IPerformanceReviewQuestionRepository _performanceReviewQuestionRepository;
        private readonly IPerformanceReviewEmployeeRepository _performanceReviewEmployeeRepository;
        private readonly IPerformanceReviewTypeRepository _typeRepository;

        public PerformanceReviewController(
            IPerformanceReviewRepository performanceReviewRepository,
            IMapper mapper,
            IPerformanceReviewQuestionRepository performanceReviewQuestionRepository,
            IPerformanceReviewAnswerRepository performanceReviewAnswerRepository,
            IPerformanceReviewEmployeeRepository performanceReviewEmployeeRepository,
            IPerformanceReviewTypeRepository performanceReviewTypeRepository
            )
        {
            _performanceReviewRepository = performanceReviewRepository;
            _mapper = mapper;
            _performanceReviewQuestionRepository = performanceReviewQuestionRepository;
            _performanceReviewEmployeeRepository = performanceReviewEmployeeRepository;
            _typeRepository = performanceReviewTypeRepository;
            _performanceReviewAnswerRepository = performanceReviewAnswerRepository;
        }

        [HttpPost("SaveReview")]
        public async Task<IActionResult> SaveReview([FromBody] PerformanceReviewRequest performanceReviewRequest)
        {
            try
            {
                PerformanceReview performanceReview;
                performanceReview = _mapper.Map<PerformanceReview>(performanceReviewRequest);

                if (performanceReviewRequest.ID > 0)
                {
                    performanceReview = await _performanceReviewRepository.GetByIdAsync(performanceReviewRequest.ID);
                    performanceReview.Name = performanceReviewRequest.Name;
                    performanceReview.StartDate = performanceReviewRequest.StartDate;
                    performanceReview.EndDate = performanceReviewRequest.EndDate;
                    performanceReview.PerformanceReviewTypeID = performanceReviewRequest.PerformanceReviewTypeID;
                    performanceReview.ModifiedBy = UserId;
                    performanceReview.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _performanceReviewRepository.UpdateAsync(performanceReview);
                    // Updating or adding performance review questions
                    foreach (var item in performanceReviewRequest.Question)
                    {
                        var question = await _performanceReviewQuestionRepository.GetQuestionByPerformanceReviewId(performanceReview.ID);

                        if (question != null)
                        {
                            question.Question = item;
                            question.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                            question.ModifiedBy = UserId;
                            await _performanceReviewQuestionRepository.UpdateAsync(question);
                        }
                        else
                        {
                            question = new PerformanceReviewQuestion
                            {
                                PerformanceReviewID = performanceReviewRequest.ID,
                                Question = item,
                                CreatedBy = UserId,
                                CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time")
                            };
                            await _performanceReviewQuestionRepository.AddAsync(question);
                        }
                    }

                    // Updating or adding selected employees for the performance review
                    foreach (var item in performanceReviewRequest.SelectedEmployeeId)
                    {
                        var reviewEmployee = await _performanceReviewEmployeeRepository.GetByIdAsync(performanceReviewRequest.ID);

                        if (reviewEmployee != null)
                        {
                            reviewEmployee.EmployeeID = item;
                            reviewEmployee.ModifiedBy = UserId;
                            reviewEmployee.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                            await _performanceReviewEmployeeRepository.UpdateAsync(reviewEmployee);
                        }
                        else
                        {
                            reviewEmployee = new PerformanceReviewEmployee
                            {
                                PerformanceReviewID = performanceReviewRequest.ID,
                                EmployeeID = item,
                                CreatedBy = UserId,
                                CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                            };
                            await _performanceReviewEmployeeRepository.AddAsync(reviewEmployee);
                        }
                    }
                }
                else
                {
                    performanceReview.Status = (int)PerformanceReviewStatus.Initiated;
                    performanceReview.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    performanceReview.CreatedBy = UserId;
                    await _performanceReviewRepository.AddAsync(performanceReview);

                    // Adding performance review questions
                    foreach (var item in performanceReviewRequest.Question)
                    {
                        var question = new PerformanceReviewQuestion
                        {
                            PerformanceReviewID = performanceReview.ID,
                            Question = item,
                            CreatedBy = UserId,
                            CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time")
                        };
                        await _performanceReviewQuestionRepository.AddAsync(question);
                    }

                    // Adding selected employees for the performance review
                    foreach (var item in performanceReviewRequest.SelectedEmployeeId)
                    {
                        var performanceReviewreviewEmployee = new PerformanceReviewEmployee
                        {
                            PerformanceReviewID = performanceReview.ID,
                            EmployeeID = item,
                            CreatedBy = UserId,
                            CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                            IsDeleted = false
                        };
                        await _performanceReviewEmployeeRepository.AddAsync(performanceReviewreviewEmployee);
                    }

                }
                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("SaveAnswer")]
        public async Task<IActionResult> SaveAnswer([FromBody] PerformanceReviewAnswerRequest performanceReviewAnswerRequest)
        {
            try
            {
                var questions = await _performanceReviewQuestionRepository.GetQuestionListByPerformanceReviewId(performanceReviewAnswerRequest.PerformanceReviewQuestionID);
                if (questions != null && questions.Count > 0)
                {
                    for (int i = 0; i < questions.Count; i++)
                    {
                        if (i < performanceReviewAnswerRequest.Answer.Count)
                        {
                            var existingAnswer = await _performanceReviewAnswerRepository.GetAnswerByQuestionAndEmployeeId(questions[i].ID, performanceReviewAnswerRequest.PerformanceReviewEmployeeID);
                            if (existingAnswer != null)
                            {
                                existingAnswer.Answer = performanceReviewAnswerRequest.Answer[i];
                                existingAnswer.ModifiedBy = UserId;
                                existingAnswer.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                                await _performanceReviewAnswerRepository.UpdateAsync(existingAnswer);
                            }
                            else
                            {
                                var answer = new PerformanceReviewAnswer
                                {
                                    PerformanceReviewQuestionID = questions[i].ID,
                                    PerformanceReviewEmployeeID = performanceReviewAnswerRequest.PerformanceReviewEmployeeID,
                                    Answer = performanceReviewAnswerRequest.Answer[i],
                                    CreatedBy = UserId,
                                    CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time")
                                };
                                await _performanceReviewAnswerRepository.AddAsync(answer);
                            }
                        }
                    }

                    var performanceReview = await _performanceReviewRepository.GetByIdAsync(performanceReviewAnswerRequest.PerformanceReviewEmployeeID);
                    if (performanceReview != null)
                    {
                        performanceReview.Status = (int)PerformanceReviewStatus.SubmittedByEmployee;
                        await _performanceReviewRepository.UpdateAsync(performanceReview);
                    }
                }
                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("SaveComments")]
        public async Task<IActionResult> SaveComments([FromBody] PerformanceReviewEmployeeRequest performanceReviewEmployeeRequest)
        {
            try
            {
                PerformanceReviewEmployee performanceReviewEmployee;
                performanceReviewEmployee = _mapper.Map<PerformanceReviewEmployee>(performanceReviewEmployeeRequest);

                bool commentsUpdated = false;
                performanceReviewEmployee = await _performanceReviewEmployeeRepository.GetByPerformanceReviewEmployeeId(performanceReviewEmployeeRequest.EmployeeID);

                if (performanceReviewEmployee != null)
                {
                    if (!string.IsNullOrEmpty(performanceReviewEmployeeRequest.EmployeeComments))
                    {
                        performanceReviewEmployee.EmployeeComments = performanceReviewEmployeeRequest.EmployeeComments;
                        commentsUpdated = true;
                    }

                    if (!string.IsNullOrEmpty(performanceReviewEmployeeRequest.TeamLeadComments))
                    {
                        performanceReviewEmployee.TeamLeadComments = performanceReviewEmployeeRequest.TeamLeadComments;
                        commentsUpdated = true;
                    }

                    if (!string.IsNullOrEmpty(performanceReviewEmployeeRequest.HRComments))
                    {
                        performanceReviewEmployee.HRComments = performanceReviewEmployeeRequest.HRComments;
                        commentsUpdated = true;
                    }

                    if (commentsUpdated)
                    {
                        performanceReviewEmployee.ModifiedBy = UserId;
                        performanceReviewEmployee.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                        await _performanceReviewEmployeeRepository.UpdateAsync(performanceReviewEmployee);
                    }

                    var performanceReview = await _performanceReviewRepository.GetByIdAsync(performanceReviewEmployeeRequest.PerformanceReviewID);
                    performanceReview.Status = commentsUpdated switch
                    {
                        true when !string.IsNullOrEmpty(performanceReviewEmployeeRequest.EmployeeComments) => (int)PerformanceReviewStatus.SubmittedByEmployee,
                        true when !string.IsNullOrEmpty(performanceReviewEmployeeRequest.TeamLeadComments) => (int)PerformanceReviewStatus.SubmittedByTeamLead,
                        true when !string.IsNullOrEmpty(performanceReviewEmployeeRequest.HRComments) => (int)PerformanceReviewStatus.CompletedByHR,
                        _ => performanceReview.Status
                    };
                    await _performanceReviewRepository.UpdateAsync(performanceReview);
                }
                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll(PerformanceReviewFilterRequest? performanceReviewFilterRequest)
        {
            try
            {
                var response = await _performanceReviewRepository.GetAll(Convert.ToInt32(UserId), performanceReviewFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetDetailById")]
        public async Task<IActionResult> GetDetailById([FromBody] long employeeId)
        {
            try
            {
                var response = await _performanceReviewRepository.GetDetailById(employeeId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetDetailByEmployeeId")]
        public async Task<IActionResult> GetDetailByEmployeeId([FromBody] long employeeId)
        {
            try
            {
                var response = await _performanceReviewRepository.GetDetailByEmployeeId(employeeId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}
