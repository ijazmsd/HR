using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.FAQ;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class FAQController : ApiBaseController
    {
        private readonly IFAQRepository _fAQRepository;
        private readonly IMapper _mapper;
        public FAQController(IFAQRepository fAQRepository, IMapper mapper)
        {
            _fAQRepository = fAQRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] FAQRequest fAQRequest)
        {
            try
            {
                FAQ fAQ;
                fAQ = _mapper.Map<FAQ>(fAQRequest);
                if (fAQRequest.Id > 0)
                {
                    fAQ = await _fAQRepository.GetById(fAQRequest.Id);
                    fAQ.Question = fAQRequest.Question;
                    fAQ.LanguageName = fAQRequest.LanguageName;
                    fAQ.ModuleId = fAQRequest.ModuleId;
                    fAQ.Answer = fAQRequest.Answer;
                    fAQ.ModifiedBy = UserId;
                    fAQ.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _fAQRepository.UpdateAsync(fAQ);
                }
                else
                {
                    fAQ.CreatedBy = UserId;
                    fAQ.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    fAQ.IsDeleted = false;
                    await _fAQRepository.AddAsync(fAQ);
                }
                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(int ModuleId)
        {
            try
            {
                var response = await _fAQRepository.GetAll(ModuleId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int Id)
        {
            try
            {
                var fAQ = await _fAQRepository.GetById(Id);

                if (fAQ != null)
                {
                    fAQ.IsDeleted = true;
                    fAQ.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _fAQRepository.UpdateAsync(fAQ);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "fAQ not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetById")]
        public async Task<IActionResult> GetById([FromBody] int Id)
        {
            try
            {
                var response = await _fAQRepository.GetById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}
