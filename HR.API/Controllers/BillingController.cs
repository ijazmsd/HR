using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Request.UserPurchased;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class BillingController : ApiBaseController
    {

        private readonly IUserPurchasedModuleRepository _userPurchasedModuleRepository;

        public BillingController(
            IUserPurchasedModuleRepository userPurchasedModuleRepository
            )
        {
            _userPurchasedModuleRepository = userPurchasedModuleRepository;
        }

        [HttpPost("GetByUserId")]
        public async Task<IActionResult> GetByUserId([FromBody] bool? IsExpired)
        {
            try
            {
                var response = await _userPurchasedModuleRepository.GetPurchasedModuleByUserID(UserId, IsExpired);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] UserPurchasedModuleRequest request)
        {
            try
            {
                UserPurchasedModule userPurchasedModule;
                if (request.Id > 0)
                {
                    userPurchasedModule = await _userPurchasedModuleRepository.GetPurchasedModuleById(request.Id);
                    userPurchasedModule.FormattedAmount = request.FormattedAmount;
                    userPurchasedModule.FormattedFee = request.FormattedFee;
                    userPurchasedModule.CardNumber = request.CardNumber;
                    userPurchasedModule.Company = request.Company;
                    await _userPurchasedModuleRepository.UpdateAsync(userPurchasedModule);
                }
                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }
}
