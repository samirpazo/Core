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
    [RoutePrefix("api/CrmHome")]
    public class CrmHomeController : BaseApiController
    {
        private ICrmService _crmService;
        public CrmHomeController(ICrmService crmService)
        {
            this._crmService = crmService;
        }

        [HttpPost]
        [Route("getStats")]
        public IHttpActionResult CrmHome_getStats(CrmHomeFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_crmService.CrmHome_getStats(obj));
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