using System;
using System.Web;
using System.Web.Http;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Security
{
    [Authorize]
    public class ConfigurationUserController : BaseApiController
    {
        private ISecurityService _securityService;
        public ConfigurationUserController(ISecurityService securityService)
        {
            _securityService = securityService;
        }
        [HttpPost]
        [Route("api/configuration/save")]
        public IHttpActionResult Create(SecConfigurationUser config, int requestID)
        {
            try
            {
                if (config != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecConfigurationUser response;

                        if (config.CfgID > 0)
                            response = _securityService.SecConfigurationUserUpdate(config, requestID);
                        else
                            response = _securityService.SecUserConfigurationInsert(config, requestID);

                        return Ok(response);

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
    }
}