using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/frztechnicalSpecification")]
    public class FrzTechnicalSpecificationController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzTechnicalSpecificationController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }



        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzTechnicalSpecification_Save(FrzTechnicalSpecificationCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzTechnicalSpecification_save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        #region Traer los parametros de acuerdo al cultivo
        [HttpPost]
        [Route("getparams")]
        public IHttpActionResult FrzTechnicalSpecification_GetParams(FrzTechnicalSpecificationCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzTechnicalSpecification_GetParams(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion





    }
}