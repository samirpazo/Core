using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;


namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/SupplyingOfLots")]
    public class PrfSupplyingOfLotsController : BaseApiController
    {
        #region Variables
        private IFreshProductionService _freshProductionService;
        private IHttpActionResult status;
        #endregion

        #region Constructor
        public PrfSupplyingOfLotsController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        #endregion

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult SupplyingOfLots_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshProductionService.SupplyingOfLots_P(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciañes Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }
                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult SupplyingOfLots_Save(int SppID, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _freshProductionService.SupplyingOfLots_Save(SppID, requestID);
                        return Ok("Guardado correctamente");
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }   
    }
}