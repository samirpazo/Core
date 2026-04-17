using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/chamberRows")]
    public class PrfChamberRowsController : BaseApiController
    {
        private readonly IFreshProductionService _freshProductionService;

        public PrfChamberRowsController(IFreshProductionService freshProductionService)
        {
            this._freshProductionService = freshProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfChamberRows_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshProductionService.PrfChamberRows_P(dtr);
                        return Ok(dta);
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
        [Route("Save")]
        public IHttpActionResult Save([FromBody] PrfChamberRows obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _freshProductionService.PrfChamberRows_Save(obj);
                        return Ok();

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

        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfChamberRows_L(PrfChamberRows filter, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var list = _freshProductionService.PrfChamberRows_L(filter);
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