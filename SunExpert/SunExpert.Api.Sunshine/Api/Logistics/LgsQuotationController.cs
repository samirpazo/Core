using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Mail;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.ServiceInterface;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/LgsQuotation")]
    public class LgsQuotationController : BaseApiController
    {
        private ILogisticsService _logisticsService;
        ISecurityService _securityService;
        public LgsQuotationController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
            _securityService = (ISecurityService)(new SecurityService());
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult LgsQuotation_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsQuotation_P(dtr);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult LgsQuotation_S(LgsQuotation obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_logisticsService.LgsQuotation_S(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }
        }

        [HttpPost]
        [Route("byid")]
        public IHttpActionResult LgsQuotation_ByID(LgsQuotationCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        return Ok(_logisticsService.LgsQuotation_ByID(dtr));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("getEmailSupplier")]
        public IHttpActionResult LgsQuotation_getEmailSupplier(string SupCode, int requestID)
        {
            try
            {
                if (SupCode != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_logisticsService.LgsQuotation_getEmailSupplier(SupCode));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("getUser")]
        public IHttpActionResult LgsQuotation_getUser(string ruc, int requestID)
        {
            try
            {
                if (ruc != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_logisticsService.LgsQuotation_getUser(ruc));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("inviteSupplier")]
        public IHttpActionResult LgsQuotation_Invite(LgsUserSupplierCE usr, int requestID)
        {
            try
            {
                if (usr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        usr.CreatedBy = requestID;
                        
                        usr.UsrInviteToken = Guid.NewGuid().ToString("N");
                        usr.UsrInviteTokenExpiration = DateTime.Now.AddDays(7);

                        return Ok(_logisticsService.LgsQuotation_Invite(usr));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}