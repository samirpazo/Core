using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/createReasonableExpectation")]
    public class ReasonableExpectationsController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public ReasonableExpectationsController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfReasonableExpectations_Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _freshProductionService.PrfReasonableExpectations_P(dtr);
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
        public IHttpActionResult PrfReasonableExpectations_Save(PrfReasonableExpectations obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfReasonableExpectations_S(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}