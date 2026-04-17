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
    [RoutePrefix("api/materialReceptionGang")]
    public class MaterialReceptionGangController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public MaterialReceptionGangController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("getGang")]
        public IHttpActionResult PrfMaterialReception_search(int requestID, int RcsID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<prfMaterialReceptionGangCE> dta = _freshProductionService.prfMaterialReceptionGang_search(RcsID);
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
        public IHttpActionResult PrfMaterialReceptionGang_save(PrfMaterialReceptionGang obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfMaterialReceptionGang_save(obj));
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