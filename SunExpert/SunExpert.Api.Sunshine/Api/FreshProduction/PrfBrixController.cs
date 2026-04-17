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
    [RoutePrefix("api/BrixFresh")]
    public class PrfBrixController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public PrfBrixController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfBrix_save(PrfBrix obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfBrix_save(obj));
                    //return Ok();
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


        #region  listado de calibres por tipo de cultivo

        [HttpPost]
        [Route("getColorForVariety")]
        public IHttpActionResult PrfBrixColorVariety_L(int VrtID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfBrixCE> dta = _freshProductionService.PrfBrixColorVariety_L(VrtID);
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


        #region Brix - Cargar Guia de Cosecha

        [HttpPost]
        [Route("getBrixGuide")]
        public IHttpActionResult PrBrixGuide_L([FromBody] PrfWeighedByBatchFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfWeighedByBatchGuideCE> dta = _freshProductionService.PrBrixGuide_L(obj);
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

        [HttpPost]
        [Route("getbyforeman")]
        public IHttpActionResult PrfBrixGetByForeman_L(PrfBrix obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (obj != null)
                    {
                        var prfBrixBd = _freshProductionService.PrfBrixGetByForeman_L(obj.RcfID.Value, obj.NtpIDForeman);

                        if (prfBrixBd == null)
                        {
                            prfBrixBd = _freshProductionService.PrfBrix_S(obj);
                        }

                        return Ok(prfBrixBd);
                    }

                    return Ok();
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
    }
}