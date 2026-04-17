using System;
using System.Web;
using System.Web.Http;
using SunExpert.Logger;
namespace SunExpert.Api.Sunshine.Api.Logger
{
    [Authorize]
    [RoutePrefix("api/Log")]
    public class LogController : BaseApiController
    {
        #region Variables

        private IHttpActionResult status;
        private ILogService _logService;

        #endregion

        #region Constructor
        public LogController(ILogService _logService)
        {
            this._logService = _logService;
        }
        #endregion


        #region Log Errors - Guardar Configuracion

        [HttpPost]
        [Route("save")]
        public IHttpActionResult Log_Save([FromBody] LogCE obj, int requestID)
        {
            try
            {

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID && obj != null)
                {

                    _logService.Log_Save(obj);
                    status = Ok();
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }
        #endregion


        #region Log Errors - Obtener Registro

        [HttpPost]
        [Route("GetRecord")]
        public IHttpActionResult LogGetRecord(int requestID)
        {
            try
            {

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    LogCE obj = new LogCE();
                    obj = _logService.GetRouteFile();

                    status = Ok(obj);
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        #endregion

    }
}