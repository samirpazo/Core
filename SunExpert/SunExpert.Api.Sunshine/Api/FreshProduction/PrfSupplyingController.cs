using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.ServiceInterface;


namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/Supplying")]
    public class PrfSupplyingController : BaseApiController
    {
        #region Variables
        private IFreshProductionService _freshProductionService;
        #endregion

        #region Constructor
        public PrfSupplyingController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        #endregion


        [HttpPost]
        [Route("getLoteReception")]
        public IHttpActionResult PrfSupplying_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfSupplyingCE> list = _freshProductionService.PrfSupplying_L();
                    return Ok(list);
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

        #region Supplying - Listar Parihuelas pendientes por abastecer
        [HttpPost]
        [Route("getSupplyingEarring")]
        public IHttpActionResult PrfSupplyingEarring_L([FromBody] PrfSupplyingFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfSupplyingEarringCE> list = _freshProductionService.PrfSupplyingEarring_L(obj);
                    return Ok(list);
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


        #region Supplying Detail - Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfSupplying_Save([FromBody] PrfSupplyingDetail obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfSupplying_Save(obj));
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
        [Route("getSupplyingEarringDetail")]
        public IHttpActionResult PrfSupplyingEarringDetail_L([FromBody] PrfSupplyingFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfSupplyingEarringCE> list = _freshProductionService.PrfSupplyingEarringDetail_L(obj);
                    return Ok(list);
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