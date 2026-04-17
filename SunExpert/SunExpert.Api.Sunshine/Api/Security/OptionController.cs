using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Security
{
    [Authorize]

    public class OptionController : BaseApiController
    {
        private ISecurityService _securityService;
        public OptionController(ISecurityService securityService)
        {
            _securityService = securityService;
        }

        #region Option
        [HttpPost]
        [Route("api/option/")]
        public IHttpActionResult GetOption(int optID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var response = _securityService.SecOption(optID);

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
        [HttpPost]
        [Route("api/option/list")]
        public IHttpActionResult GetOptions(byte secStatus, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var response = _securityService.SecOptions(secStatus);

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

        [HttpPost]
        [Route("api/option/save")]
        public IHttpActionResult Save([FromBody] SecOption opt, int requestID)
        {
            try
            {
                if (opt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecOption response;
                        if (opt.OptID > 0)

                            response = _securityService.SecOptionUpdate(opt, requestID);
                        else
                            response = _securityService.SecOptionInsert(opt, requestID);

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
        [HttpPost]
        [Route("api/option/savemenu")]
        public IHttpActionResult SaveMenu([FromBody] List<SecOption> list, int requestID)
        {
            try
            {
                if (list != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        if (list.Count > 0)
                            _securityService.SecOptionUpdate(list, requestID);

                        return Ok();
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
        #endregion
    }
}
