using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Translation;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HR.API.Controllers
{
    public class TranslationController : ApiBaseController
    {
        private readonly ITranslationRepository _translationRepository;
        private readonly IMapper _mapper;
        public TranslationController(ITranslationRepository translationRepository, IMapper mapper)
        {
            _translationRepository = translationRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] TranslationRequest translationRequest)
        {
            try
            {
                Translation translation;
                translation = _mapper.Map<Translation>(translationRequest);

                if (translationRequest.TranslationId > 0)
                {
                    translation = await _translationRepository.GetByIdAsync(translationRequest.TranslationId);

                    if (translation != null)
                    {
                        translation.Url = translationRequest.Url;
                        translation.TranslationKey = translationRequest.TranslationKey;
                        translation.TranslationType = translationRequest.TranslationType;
                        translation.Value_Ar = translationRequest.Value_Ar;
                        translation.Value_En = translationRequest.Value_En;
                        translation.ReferenceScreen = translationRequest.ReferenceScreen;
                        translation.ModifiedBy = UserId;
                        translation.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                        await _translationRepository.UpdateAsync(translation);
                    }
                    else
                    {
                        return Ok(new SharedResponse(false, 404, "Translation not found", null));
                    }
                }
                else
                {

                    translation.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    translation.CreatedBy = UserId;
                    await _translationRepository.AddAsync(translation);
                }

                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var response = await _translationRepository.GetAll();
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        [HttpPost("GetById")]
        public async Task<IActionResult> GetById([FromBody] long Id)
        {
            try
            {
                var response = await _translationRepository.GetById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] long Id)
        {
            try
            {
                var translation = await _translationRepository.GetByIdAsync(Id);
                if (translation != null)
                {
                    translation.IsDeleted = true;
                    translation.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _translationRepository.UpdateAsync(translation);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "translation not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}
