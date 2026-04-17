using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Security
{
    [Authorize]

    public class UserSAPController : BaseApiController
    {
        private ISecurityService _securityService;

        public UserSAPController(ISecurityService securityService)
        {
            _securityService = securityService;
        }
        [HttpPost]
        [Route("api/userSAP/listLocked")]
        public IHttpActionResult ListLocked(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                        return Ok(_securityService.SecSAPListLocked());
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
        [Route("api/userSAP/list")]
        public IHttpActionResult List(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                        return Ok(_securityService.SecSAPList());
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
        [Route("api/userSAP/listUsers")]
        public IHttpActionResult ListUsers(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                        return Ok(_securityService.ListUsers());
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
        [Route("api/userSAP/enabled")]
        public IHttpActionResult Enabled([FromBody] SecUserSAPCE opt, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = opt.UssUserID });

                if (opt != null && userSAP != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _securityService.SecSAPEnableUser(opt.UssUserCode, opt.UssIP, requestID);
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
        [HttpPost]
        [Route("api/userSAP/changePassword")]
        public async Task<IHttpActionResult> ChangePassword([FromBody] SecUserSAPCE opt, int requestID)
        {
            try
            {
                if (opt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _securityService.SecSAPChangePassword(opt);
                        _securityService.SecSAPMustChangePassword(opt.UssUserCode);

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
        [HttpPost]
        [Route("api/userSAP/mustchangepassword")]
        public IHttpActionResult MustChangePassword([FromBody] SecUserSAPCE opt, int requestID)
        {
            try
            {
                if (opt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _securityService.SecSAPMustChangePassword(opt.UssUserCode);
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
        [HttpPost]
        [Route("api/userSAP/save")]
        public IHttpActionResult Save([FromBody] SecUserSAPCE uss, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecUserSAP usr;
                        if (uss.SecStatus == 1)
                            usr = _securityService.SecUserSAPInsert(uss, requestID);
                        else
                            usr = _securityService.SecUserSAPUpdate(uss, requestID);

                        return Ok(usr);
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
        [Route("api/userSAP/saveServiceLayer")]
        public async Task<IHttpActionResult> saveServiceLayer([FromBody] SecUserSAPCE uss, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecUserSAP usr;
                        if (uss.SecStatus == 1)
                            usr = await _securityService.SecUserSAPInsert(uss, requestID, true);
                        else
                            usr = _securityService.SecUserSAPUpdate(uss, requestID);

                        return Ok(usr);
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
        [Route("api/userSAP/SecUserSAPCEByUser")]
        public IHttpActionResult SecUserSAPCEByUser(int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });

                if (userSAP != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(userSAP);
                    }
                    else { return BadRequest("Credenciales Incorrectas"); }


                }
                else { return BadRequest("Credenciales Incorrectas"); }

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("api/userSAP/getIP")]
        public IHttpActionResult GetIP(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        // Obtener IP del cliente
                        string ip = HttpContext.Current?.Request?.UserHostAddress;

                        // Si hay cabecera de proxy (como en balanceadores o nginx)
                        string forwarded = HttpContext.Current?.Request?.Headers["X-Forwarded-For"];

                        if (!string.IsNullOrEmpty(forwarded))
                        {
                            // Tomar la primera IP si hay varias
                            ip = forwarded.Split(',')[0];
                        }

                        // Si es localhost en IPv6, convertir a IPv4
                        if (ip == "::1")
                            ip = "127.0.0.1";

                        return Ok(new { ip = ip });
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
        [Route("api/userSAP/toggleuser")]
        public IHttpActionResult ToggleUser([FromBody] SecUserSunExpertCE obj, int requestID)
        {
            try
            {
                if (obj != null &&  requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _securityService.ToggleUser(obj, requestID);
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

        [HttpPost]
        [Route("api/userSAP/toggleusersap")]
        public IHttpActionResult ToggleUserSap([FromBody] SecUserSAPCE opt, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = opt.UssUserID });

                if (opt != null && userSAP != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _securityService.ToggleUserSap(opt.UssUserCode, opt.UssIP, opt.Locked, requestID);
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
    }
}