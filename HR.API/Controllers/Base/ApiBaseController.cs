using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HR.API.Controllers.Base
{
    [EnableCors("Trusted")]
    [Produces("application/json")]
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ApiBaseController : ControllerBase
    {
        protected int UserId
        {
            get
            {
                var claim = User.Claims.Where(c => c.Type == ClaimsIdentity.DefaultNameClaimType).ToList();
                if (claim.Count > 0)
                {
                    return Convert.ToInt32(User.Claims?.FirstOrDefault(c => c.Type == ClaimsIdentity.DefaultNameClaimType)?.Value);
                }
                else
                {
                    return 0;
                }
            }
        }
        protected string GetHostName()
        {
            var request = Request;
            var scheme = request.Scheme;
            var host = request.Host.Value;
            return $"{scheme}://{host}";
        }
        //public readonly SiteConfig _siteConfig;

        //public ApiBaseController(ISiteConfigService siteConfigService = null)
        //{
        //    if (siteConfigService != null)
        //        _siteConfig = siteConfigService.GetSiteConfigs();
        //}
    }
}
