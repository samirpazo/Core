using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/processlayette")]
    public class ProcessLayetteController : BaseApiController
    {
        public IFreshProductionService freshProductionService;
        public ProcessLayetteController(IFreshProductionService _freshProductionService)
        {
            this.freshProductionService = _freshProductionService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfProcessLayette_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = freshProductionService.ProcessLayetteP(dtr);
                        return Ok(da);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfProcessLayette_Save(PrfProcessLayette obj, int requestID)
        {
            try
            {
                obj.PlyTimeBegin = DateTime.Now;
                obj.PlyTimeEnd = DateTime.Now;
                obj.SecCreate = DateTime.Now;
                obj.SecUpdate = DateTime.Now;

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    freshProductionService.ProcessLayetteS(obj);
                    return Ok(obj);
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
