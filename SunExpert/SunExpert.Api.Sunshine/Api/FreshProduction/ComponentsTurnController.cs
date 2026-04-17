using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    //[Authorize]
    [RoutePrefix("api/listTurn")]
    public class ComponentsTurnController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public ComponentsTurnController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }
        [HttpPost]
        [Route("listTurn")]
        public IHttpActionResult listTurn()
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                //if (usrCurrent == requestID)
                //{
                List<PrfTurnCE> list = _freshProductionService.ListTurn();
                return Ok(list);
                //}
                //else
                //return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
