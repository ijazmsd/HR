using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Request.Country;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class CountriesController : ApiBaseController
    {

        private readonly ICountryRepository _countriesRepository;
        private readonly IMapper _mapper;
        public CountriesController(ICountryRepository countriesRepository,
            IMapper mapper)
        {
            _countriesRepository = countriesRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] CountryRequest countryRequest)
        {
            try
            {
                Country country;
                country = _mapper.Map<Country>(countryRequest);
                if (countryRequest.Id > 0)
                {
                    country = await _countriesRepository.GetByIdAsync(countryRequest.Id);
                    country.Title = countryRequest.Title;
                    await _countriesRepository.UpdateAsync(country);
                }
                else
                {
                    await _countriesRepository.AddAsync(country);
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
                var response = await _countriesRepository.ListAllAsync();
                return Ok(new SharedResponse(true, 200, "Success", response));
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
                var response = await _countriesRepository.GetByIdAsync(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}
