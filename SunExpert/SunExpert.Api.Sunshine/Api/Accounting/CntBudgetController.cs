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
    [RoutePrefix("api/CntBudget")]
    public class CntBudgetController : BaseApiController
    {

        private IAccountingService _accountingService;
        ISecurityService _securityService;

        public CntBudgetController(IAccountingService _accountingService)
        {
            _securityService = (ISecurityService)(new SecurityService());
            this._accountingService = _accountingService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult CntBudget_P([FromBody] DataTableRequest dtr, int requestID)
        {
            if (dtr != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    DataTableAdapter dta = _accountingService.CntBudget_P(dtr);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }

        [HttpPost]
        [Route("create")]
        public IHttpActionResult CreateBudget([FromBody] CntBudget prs, int usrID)
        {
            try
            {
                if (prs != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _accountingService.CreateBudget(prs, usrID);

                    return Ok(new { usrID = response });

                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        [HttpPost]
        [Route("saveDetail")]
        public IHttpActionResult CntBudget_SaveDetail(CntbudgetDetail wkr, int requestID)
        {
            try
            {
                if (wkr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        int response = _accountingService.CntBudget_SaveDetail(wkr, requestID);

                        return Ok(new { requestID = response });

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        [HttpPost]
        [Route("listBudgetDetail")]
        public IHttpActionResult CntBudgetDetail_L(CntBudgetDetailCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _accountingService.CntBudgetDetail_L(obj);
                        return Ok(dta);
                    }
                    else return BadRequest("Credeciales incorrectas");
                }
                else
                    return BadRequest("Credeciales incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("save")]
        public IHttpActionResult CntBudget_S([FromBody] CntBudget wkr, int requestID)
        {
            try
            {
                if (wkr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        int response = _accountingService.CntBudget_S(wkr, requestID);

                        return Ok(new { requestID = response });

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
    }
}