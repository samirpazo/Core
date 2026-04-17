using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;


namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/weighedByBatch")]
    public class WeighedByBatchController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public WeighedByBatchController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("getGuideForeman")]
        public IHttpActionResult PrWeighedByBatch_S(int requestID, string HvsID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfWeighedByBatchCE> dta = _freshProductionService.PrfWeighedByBatch_S(HvsID);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }




        #region Weighed By Batch - Cargar Puertas All

        [HttpPost]
        [Route("getDoorAll")]
        public IHttpActionResult PrWeighedByBatchDoorAll_L([FromBody] PrfWeighedByBatchFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfWeighedByBatchDoorCE> dta = _freshProductionService.PrWeighedByBatchDoorAll_L(obj);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Weighed By Batch - Cargar Guia de Cosecha

        [HttpPost]
        [Route("getHarvestGuide")]
        public IHttpActionResult PrWeighedByBatchGuide_L([FromBody] PrfWeighedByBatchFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfWeighedByBatchGuideCE> dta = _freshProductionService.PrWeighedByBatchGuide_L(obj);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Weighed By Batch - Cargar Puerta

        [HttpPost]
        [Route("getDoor")]
        public IHttpActionResult PrWeighedByBatchDoor_L([FromBody] PrfWeighedByBatchFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfWeighedByBatchDoorCE> dta = _freshProductionService.PrWeighedByBatchDoor_L(obj);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Weighed By Batch - Cargar Pesados

        [HttpPost]
        [Route("getWeighedBatch")]
        public IHttpActionResult PrWeighedByBatch_L([FromBody] PrfWeighedByBatchFilter obj, int requestID)

        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfWeighedByBatchCE> dta = _freshProductionService.PrWeighedByBatch_L(obj);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region Weighed By Batch - Grabar Pesado

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrWeighedByBatch_Save(PrfWeighedByBatch obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfWeighedByBatch_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        #endregion


    }
}