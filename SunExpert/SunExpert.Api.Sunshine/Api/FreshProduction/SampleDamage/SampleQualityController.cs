using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction.SampleDamage
{
    [Authorize]
    [RoutePrefix("api/samplequality")]
    public class SampleQualityController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public SampleQualityController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("saveFooter")]
        public IHttpActionResult PrfSampleQuality_SaveFootter([FromBody] PrfSampleQuality alh, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfSampleQuality_saveFooter(alh);

                    return Ok(alh);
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

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfSampleQuality_Save([FromBody] PrfSampleQuality alh, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfSampleQuality_save(alh);
                    _freshProductionService.PrfSampleQualityDamageHead_UpdateGroup(alh);
                    return Ok(alh);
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
        [HttpPost]
        [Route("find")]
        public IHttpActionResult PrfSampleQuality_S(int RcfID, int NtpIDForeman, int isSample, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_freshProductionService.PrfSampleQuality_S(RcfID, NtpIDForeman, isSample));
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
        [Route("savedetail")]
        public IHttpActionResult PrfSampleQualityDamage_Save(PrfSampleQualityDamage obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfSampleQualityDamage_Save(obj);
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


        [HttpPost]
        [Route("savehead")]
        public IHttpActionResult PrfSampleQualityDamageHead_Save([FromBody] PrfSampleQualityDamageHead obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    return Ok(_freshProductionService.PrfSampleQualityDamageHead_Save(obj));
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


        [HttpPost]
        [Route("listhead")]
        public IHttpActionResult PrfSampleQualityDamageHead_L([FromBody] PrfSampleQualityDamageHeadCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    return Ok(_freshProductionService.PrfSampleQualityDamageHead_L(obj));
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


        [HttpPost]
        [Route("sumgroup")]
        public IHttpActionResult PrfSampleQualityDamageDetail_SumGroup(int RcfID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    return Ok(_freshProductionService.PrfSampleQualityDamageDetail_SumGroup(RcfID));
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


        #region Buscar los detalles (PrfSampleQualityDamage) por su cabecera (PrfSampleQualityDamageHead)
        [HttpPost]
        [Route("searchbyhead")]
        public IHttpActionResult PrfSampleQualityDamage_SearchByHead(int SqhID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    return Ok(_freshProductionService.PrfSampleQualityDamage_SearchByHead(SqhID));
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

        [HttpPost]
        [Route("saveswitchv")]
        public IHttpActionResult PrfSampleQuality_Saveswitchv(PrfSampleQuality switchv, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID && switchv != null)
                {
                    _freshProductionService.PrfSampleQuality_Saveswitchv(switchv);

                    return Ok(switchv);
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

        [HttpPost]
        [Route("findSample")]
        public IHttpActionResult PrfSampleQuality_findSampleByRcfID(PrfSampleQuality samplequality, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID && samplequality != null)
                {
                    samplequality = _freshProductionService.PrfSampleQuality_findSampleByRcfID(samplequality);

                    return Ok(samplequality);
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

        [HttpPost]
        [Route("saveObsBrix")]
        public IHttpActionResult PrfSampleQuality_saveObsBrix(PrfSampleQualityBrixCE samplequality, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID && samplequality != null)
                {
                    samplequality.UsrCreateId = usrCurrent;
                    samplequality = _freshProductionService.PrfSampleQuality_saveObsBrix(samplequality);

                    return Ok(samplequality);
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
