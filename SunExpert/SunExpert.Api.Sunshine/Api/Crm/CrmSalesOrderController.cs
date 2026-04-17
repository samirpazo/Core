using SunExpert.Crm.Domain;
using SunExpert.Crm.Domain.Customize;
using SunExpert.Crm.Domain.Filter;
using SunExpert.Crm.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.Logistics.Domain;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Crm
{
    [Authorize]
    [RoutePrefix("api/CrmSalesOrder")]
    public class CrmSalesOrderController : BaseApiController
    {
        private ICrmService _crmService;
        public CrmSalesOrderController(ICrmService crmService)
        {
            this._crmService = crmService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult CrmSalesOrder_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _crmService.CrmSalesOrder_P(dtr);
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
        [Route("getTracking")]
        public IHttpActionResult CrmSalesOrder_getTracking(CrmSalesOrderCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_crmService.CrmSalesOrder_getTracking(obj));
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