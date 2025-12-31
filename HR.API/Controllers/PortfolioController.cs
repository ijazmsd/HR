using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Request.Portfolio;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class PortfolioController : ApiBaseController
    {

        private readonly IPortfolioRepository _portfolioRepository;
        private readonly IMapper _mapper;

        public PortfolioController(
            IPortfolioRepository portfolioRepository,
            IMapper mapper
            )
        {
            _portfolioRepository = portfolioRepository;
            _mapper = mapper;
        }
        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] PortfolioRequest portfolioRequest)
        {
            try
            {
                Portfolio portfolio;
                portfolio = _mapper.Map<Portfolio>(portfolioRequest);
                if (portfolioRequest.ID > 0)
                {
                    portfolio = await _portfolioRepository.GetByIdAsync(portfolioRequest.ID);
                    portfolio.PortfolioName = portfolioRequest.PortfolioName;
                    portfolio.PortfolioStatus = portfolioRequest.PortfolioStatus;
                    await _portfolioRepository.UpdateAsync(portfolio);
                }
                else
                {
                    portfolio.CreatedBy = UserId;
                    portfolio.PortfolioStatus = portfolioRequest.PortfolioStatus;
                    await _portfolioRepository.AddAsync(portfolio);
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
                var response = await _portfolioRepository.GetAll(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById([FromBody] int Id)
        {
            try
            {
                var response = await _portfolioRepository.GetById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}
