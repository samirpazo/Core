using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/createlayette")]
    public class CreateLayetteController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public CreateLayetteController(IFreshProductionService _freshProductionServis)
        {
            this._freshProductionService = _freshProductionServis;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfCreateLayette_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _freshProductionService.PrfCreateLayette_p(dtr);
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
        public IHttpActionResult PrfCreateLayette_S(PrfCreateLayette obj, int requestID)
        {
            try
            {
                obj.SecCreate = DateTime.Now;
                obj.SecUpdate = DateTime.Now;
                obj.CreateLayetteDetail[0].UsrCreateID = base.GetCurrentUserId(HttpContext.Current);

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfCreateLayette_S(obj));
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
        public IHttpActionResult PrfLayette_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfLayette_L());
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
        [Route("getrowcolumncooling")]
        public IHttpActionResult PrfLayette_getRowColumnCooling(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfLayette_getRowColumnCooling());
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
        [Route("listParihuela")]
        public IHttpActionResult ListPallet(int requestID, int LayID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.ListPalett(LayID));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}