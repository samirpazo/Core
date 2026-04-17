using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/armedFinishedProductHydration")]
    public class PrfArmedFinishedProductHydrationController : BaseApiController
    {
        private IHttpActionResult status;
        private IFreshProductionService _freshProductionService;
        public PrfArmedFinishedProductHydrationController(IFreshProductionService _freshProductionService, ISecurityService _securityService)
        {
            this._freshProductionService = _freshProductionService;
        }

        #region Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfArmedFinishedProductHydration_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshProductionService.PrfArmedFinishedProductHydration_P(dtr);
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
            return status;
        }
        #endregion

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfArmedFinishedProductHydration_Save(PrfArmedFinishedProductHydration obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_freshProductionService.PrfArmedFinishedProductHydration_Save(obj));
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return status;
        }
        #endregion
    }
}