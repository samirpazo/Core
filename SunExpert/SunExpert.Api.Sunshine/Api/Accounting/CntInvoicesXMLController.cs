using System;
using System.Web;
using System.Web.Http;
using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Accounting.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Accounting
{
    [Authorize]
    [RoutePrefix("api/CntInvoicesXML")]
    public class CntInvoicesXMLController : BaseApiController
    {

        private IAccountingService _accountingService;
        ISecurityService _securityService;

        public CntInvoicesXMLController(IAccountingService _accountingService)
        {
            _securityService = (ISecurityService)(new SecurityService());
            this._accountingService = _accountingService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult CntInvoicesXML_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _accountingService.CntInvoicesXML_P(dtr);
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
        public IHttpActionResult CntInvoicesXML_Save(CntInvoicesXML obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_accountingService.CntInvoicesXML_Save(ref obj));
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
        [Route("detailByInvoice")]
        public IHttpActionResult detailByInvoice(CntInvoicesXMLCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_accountingService.CntInvoicesXML_Detail(dtr));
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