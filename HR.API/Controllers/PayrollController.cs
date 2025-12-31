using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Payroll;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class PayrollController : ApiBaseController
    {

        private readonly IPayrollRepository _payrollRepository;
        private readonly IMapper _mapper;
        private readonly IPayrollDetailRepository _payrollDetailRepository;

        public PayrollController(
            IPayrollRepository payrollRepository,
            IMapper mapper, IPayrollDetailRepository payrollDetailRepository
            )
        {
            _payrollRepository = payrollRepository;
            _mapper = mapper;
            _payrollDetailRepository = payrollDetailRepository;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] PayrollRequest payrollRequest)
        {
            try
            {
                Payroll payroll;
                if (payrollRequest.ID > 0)
                {
                    payroll = await _payrollRepository.GetByIdAsync(payrollRequest.ID);
                    _mapper.Map(payrollRequest, payroll);
                    payroll.ModifiedBy = UserId;
                    payroll.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _payrollRepository.UpdateAsync(payroll);

                    if (payrollRequest.PayrollDetailRequests != null)
                    {
                        foreach (var detailRequest in payrollRequest.PayrollDetailRequests)
                        {
                            var payrollDetail = await _payrollDetailRepository.GetByIdAsync(detailRequest.ID);
                            if (payrollDetail != null)
                            {
                                _mapper.Map(detailRequest, payrollDetail);
                                payrollDetail.Salary = detailRequest.Salary;
                                payrollDetail.EmployeeID = detailRequest.EmployeeID;
                                payrollDetail.PayrollID = payrollRequest.ID;
                                payrollDetail.ModifiedBy = UserId;
                                payrollDetail.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                                await _payrollDetailRepository.UpdateAsync(payrollDetail);
                            }
                            else
                            {
                                payrollDetail = _mapper.Map<PayrollDetail>(detailRequest);
                                payrollDetail.PayrollID = payroll.ID;
                                payrollDetail.CreatedBy = UserId;
                                payrollDetail.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                                payrollDetail.IsDeleted = false;
                                await _payrollDetailRepository.AddAsync(payrollDetail);
                            }
                        }
                    }
                }
                else
                {
                    payroll = _mapper.Map<Payroll>(payrollRequest);
                    payroll.CreatedBy = UserId;
                    payroll.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    payroll.IsDeleted = false;
                    await _payrollRepository.AddAsync(payroll);

                    if (payrollRequest.PayrollDetailRequests != null)
                    {
                        foreach (var detailRequest in payrollRequest.PayrollDetailRequests)
                        {
                            var payrollDetail = _mapper.Map<PayrollDetail>(detailRequest);
                            payrollDetail.PayrollID = payroll.ID;
                            payrollDetail.CreatedBy = UserId;
                            payrollDetail.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                            payrollDetail.IsDeleted = false;
                            await _payrollDetailRepository.AddAsync(payrollDetail);
                        }
                    }
                }

                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody]  PayrollFilterRequest? payrollFilterRequest)
        {
            try
            {
                var response = await _payrollRepository.GetAll(Convert.ToInt32(UserId), payrollFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetByID")]
        public async Task<IActionResult> GetByID([FromBody] long payrollId)
        {
            try
            {
                var response = await _payrollDetailRepository.GetByID(payrollId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] long payrollId)
        {
            try
            {
                var payroll = await _payrollRepository.GetByIdAsync(payrollId);

                if (payroll != null)
                {
                    payroll.IsDeleted = true;
                    payroll.DeletedBy = UserId;
                    payroll.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _payrollRepository.UpdateAsync(payroll);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "Payroll not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }
}
