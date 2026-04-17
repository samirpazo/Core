using SunExpert.Accounting.Domain.Entity;
using SunExpert.Accounting.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;
using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Accounting
{
    [Authorize]
    [RoutePrefix("api/CntBudgetAgile")]
    public class CntBudgetAgileController : BaseApiController
    {
        private IAccountingService _accountingService;
        ISecurityService _securityService;

        public CntBudgetAgileController(IAccountingService _accountingService)
        {
            _securityService = (ISecurityService)(new SecurityService());
            this._accountingService = _accountingService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult CntBudgetAgile_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _accountingService.CntBudgetAgile_P(dtr);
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
        public IHttpActionResult CntBudgetAgile_S(CntBudgetAgile obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_accountingService.CntBudgetAgile_S(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}