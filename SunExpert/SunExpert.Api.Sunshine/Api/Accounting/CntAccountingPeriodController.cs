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
    [RoutePrefix("api/AccountingPeriod")]
    public class CntAccountingPeriodController : BaseApiController
    {

        private IAccountingService _accountingService;
        ISecurityService _securityService;

        public CntAccountingPeriodController(IAccountingService _accountingService)
        {
            _securityService = (ISecurityService)(new SecurityService());
            this._accountingService = _accountingService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult CntAccountingPeriod_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _accountingService.CntAccountingPeriod_P(dtr);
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
        public IHttpActionResult CntAccountingPeriod_Save(CntAccountingPeriod obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_accountingService.CntAccountingPeriod_Save(obj));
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