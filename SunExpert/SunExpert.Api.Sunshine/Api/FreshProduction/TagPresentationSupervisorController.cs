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
    [RoutePrefix("api/tagpresentationsupervisor")]
    public class TagPresentationSupervisorController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public TagPresentationSupervisorController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfTagPresentationSupervisor_S(PrfTagPresentationSupervisor tps, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    return Ok(_freshProductionService.PrfTagPresentationSupervisor_S(tps));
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
        [Route("listLot")]
        public IHttpActionResult PrfTagLotproduction_List(PrfTagLotproductionCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfTagLotproductionCE> list = _freshProductionService.PrfTagLotproduction_List(obj);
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


        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfTagPresentationSupervisor_Print(byte TypeArea, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfTagPresentationSupervisorCE> tps = _freshProductionService.PrfTagPresentationSupervisor_Print(TypeArea);
                    return Ok(tps);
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