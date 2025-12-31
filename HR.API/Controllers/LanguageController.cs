using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Language;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class LanguageController : ApiBaseController
    {

        private readonly ILanguageRepository _languageRepository;
        private readonly IMapper _mapper;

        public LanguageController(
            ILanguageRepository languageRepository,
            IMapper mapper
            )
        {
            _languageRepository = languageRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] LanguageRequest languageRequest)
        {
            try
            {
                Languages language;
                language = _mapper.Map<Languages>(languageRequest);
                if (language.Id > 0)
                {
                    language = await _languageRepository.GetByIdAsync(languageRequest.Id);
                    language.Language1 = languageRequest.Language1;
                    await _languageRepository.UpdateAsync(language);
                }
                else
                {
                    language.CreatedBy = UserId;
                    language.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _languageRepository.AddAsync(language);
                }
                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var response = await _languageRepository.GetAll(UserId);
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
                var language = await _languageRepository.GetByIdAsync(Id);

                if (language != null)
                {
                    language.IsDeleted = true;
                    language.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _languageRepository.UpdateAsync(language);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "language not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }
}
