using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;


namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/materialReceptionTransport")]
    public class MaterialReceptionTransportController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public MaterialReceptionTransportController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("getTransport")]
        public IHttpActionResult PrfMaterialReception_search(int requestID, int RcsID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfMaterialReceptionTransportCE> dta = _freshProductionService.PrfMaterialReceptionTransport_search(RcsID);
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



        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfMaterialReceptionTransport_save(PrfMaterialReceptionTransport obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfMaterialReceptionTransport_save(obj));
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
    }
}