using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;


namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/orderRequest")]
    public class OrderRequestCalibratedController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public OrderRequestCalibratedController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfOrderRequestCalibrated_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _freshProductionService.PrfOrderRequestCalibrated_P(dtr);
                        return Ok(da);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Paginación Incorrecta");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfOrderRequestCalibrated_Save(PrfOrderRequestCalibrated obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfOrderRequestCalibrated_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        #region Order Detail
        [HttpPost]
        [Route("GetDetail")]
        public IHttpActionResult PrfOrderRequestCalibratedDetail_S([FromBody] PrfOrderRequestCalibratedDetailCE obj, int requestID)
        {
            try
            {

                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_freshProductionService.PrfOrderRequestCalibratedDetail_S(obj));
                    }
                    else { return BadRequest("Credenciales Incorrectas"); }


                }
                else { return BadRequest("Credenciales Incorrectas"); }

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion


        #region Obtener las ordenes activas
        [Route("orderrequestinprocess")]
        public IHttpActionResult PrfOrderRequestCalibrated_InProcess(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfOrderRequestCalibrated_InProcess());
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


    }
}