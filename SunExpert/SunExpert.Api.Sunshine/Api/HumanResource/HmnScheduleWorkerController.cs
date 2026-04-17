using System;
using System.Web;
using System.Web.Http;
using Hangfire;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/hmnScheduleWorker")]
    public class HmnScheduleWorkerController : BaseApiController
    {
        private IHttpActionResult status;

        IHumanResourceService _humanresourceService;
        public HmnScheduleWorkerController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnScheduleWorker_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _humanresourceService.HmnScheduleWorker_P(dtr);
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
        [Route("save")]
        public IHttpActionResult HmnScheduleWorker_S(HmnScheduleWorker obj, int requestID)
        {
            try
            {
                if (obj == null || requestID <= 0)
                    return BadRequest("Credenciales Incorrectas");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                // Configurar fecha final si es indefinido
                obj.SdwDateEnd = (obj.SdwUndefined != 0) ? null : obj.SdwDateEnd;

                var rpt = _humanresourceService.HmnScheduleWorker_S(obj);

                return Ok(new
                {
                    Message = "El horario se está guardando en segundo plano"
                });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #region Listar
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnScheduleWorker_L()
        {
            try
            {
                var dta = _humanresourceService.HmnScheduleWorker_L();
                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
    }
}