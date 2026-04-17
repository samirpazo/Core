using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/PrfBrixColorCultive")]
    public class PrfPrfBrixColorCultiveController : BaseApiController
    {

        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;

        #endregion

        #region Constructor
        public PrfPrfBrixColorCultiveController(IFreshProductionService _freshproductionService)
        {
            this._freshproductionService = _freshproductionService;
        }
        #endregion

        #region Color - Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfColor_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfColor_P(dtr);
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

        #region Color - Save

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfColor_Save([FromBody] PrfBrixColorCultive obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfColor_Save(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        #endregion
    }
}