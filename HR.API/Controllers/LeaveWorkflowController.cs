using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using HR.Shared.Request.ApprovalLeaveWorkflow;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class LeaveWorkflowController : ApiBaseController
    {
        private readonly IApprovalLeaveWorkflowRepository _workflowRepository;
        private readonly IMapper _mapper;
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveBalanceRepository _leaveBalanceRepository;
        public LeaveWorkflowController(IApprovalLeaveWorkflowRepository workflowRepository,
             IMapper mapper,
             ILeaveRequestRepository leaveRequestRepository,
             ILeaveBalanceRepository leaveBalanceRepository
            )
        {
            _workflowRepository = workflowRepository;
            _mapper = mapper;
            _leaveRequestRepository = leaveRequestRepository;
            _leaveBalanceRepository = leaveBalanceRepository;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] ApprovalLeaveWorkflowRequest? approvalLeaveWorkflowRequest)
        {
            try
            {
                ApprovalLeaveWorkflow leaveWorkflow = _mapper.Map<ApprovalLeaveWorkflow>(approvalLeaveWorkflowRequest);
                if (approvalLeaveWorkflowRequest.Id > 0)
                {
                    ApprovalLeaveWorkflow? existingWorkflow = await _workflowRepository.GetByIdAsync(approvalLeaveWorkflowRequest.Id);
                    if (existingWorkflow != null)
                    {
                        existingWorkflow.LeaveRequestId = leaveWorkflow.LeaveRequestId;
                        existingWorkflow.ApproverId = UserId;
                        existingWorkflow.ApprovalStatus = existingWorkflow.ApprovalStatus;
                        existingWorkflow.Comments = leaveWorkflow.Comments;
                        existingWorkflow.ModifiedBy = UserId;
                        existingWorkflow.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                        await _workflowRepository.UpdateAsync(existingWorkflow);
                    }
                    else
                    {
                        return Ok(new SharedResponse(false, 404, "Workflow not found", null));
                    }
                }
                else
                {
                    leaveWorkflow.CreatedBy = UserId;
                    leaveWorkflow.ApproverId = UserId;
                    leaveWorkflow.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _workflowRepository.AddAsync(leaveWorkflow);

                    LeaveRequest existingLeaveRequest = await _leaveRequestRepository.GetById(approvalLeaveWorkflowRequest.LeaveRequestId);
                    if (existingLeaveRequest != null)
                    {
                        existingLeaveRequest.Status = approvalLeaveWorkflowRequest.ApprovalStatus;
                        existingLeaveRequest.Comments = approvalLeaveWorkflowRequest.Comments;
                        existingLeaveRequest.ModifiedBy = UserId;
                        existingLeaveRequest.ApprovedBy = UserId;
                        existingLeaveRequest.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                        await _leaveRequestRepository.UpdateAsync(existingLeaveRequest);

                        if (leaveWorkflow.ApprovalStatus == (int)LeaveRequestStatus.Approved)
                        {
                            await UpdateLeaveBalance(leaveWorkflow.LeaveRequestId);
                        }
                    }
                }

                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {

                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        protected async Task UpdateLeaveBalance(long leaveRequestId)
        {
            LeaveRequest? leaveRequest = await _leaveRequestRepository.GetById(leaveRequestId);
            if (leaveRequest != null)
            {
                LeaveBalance? leaveBalance = await _leaveBalanceRepository.GetByEmployeeIdAndLeaveTypeIdAndYear(
                    leaveRequest.EmployeeId, (int)leaveRequest.LeaveTypeId, DateTime.Now.Year);

                if (leaveBalance != null)
                {
                    leaveBalance.RemainingDays -= leaveRequest.TotalDays;
                    leaveBalance.ModifiedBy = UserId;
                    leaveBalance.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _leaveBalanceRepository.UpdateAsync(leaveBalance);
                }
                else
                {
                    // Create a new leave balance record if it doesn't exist
                    leaveBalance = new LeaveBalance
                    {
                        EmployeeId = leaveRequest.EmployeeId,
                        LeaveTypeId = leaveRequest.LeaveTypeId,
                        Year = DateTime.Now.Year,
                        TotalDays = leaveRequest.TotalDays,
                        RemainingDays = leaveRequest.TotalDays - leaveRequest.TotalDays,
                        CreatedBy = UserId,
                        CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time")
                    };

                    await _leaveBalanceRepository.AddAsync(leaveBalance);
                }
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById([FromBody] int Id)
        {
            try
            {
                var response = await _workflowRepository.GetById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }

        }

    }
}
