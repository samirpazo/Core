using SunExpert.General.Domain.Entity;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.General
{

    [Authorize]
    [RoutePrefix("api/genobjectalias")]
    public class GenObjectAliasController : BaseApiController
    {
        IGeneralService _generalService;
        // GET: Definition
        public GenObjectAliasController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr == null) return BadRequest("Parámetros inválidos");
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                var dta = _generalService.GenObjectAlias_P(dtr);
                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult Save([FromBody] GenObjectAlias obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                obj.UsrCreateID = requestID;
                var saved = _generalService.GenObjectAlias_S(obj, usrCurrent);
                return Ok(saved);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("get")]
        public IHttpActionResult Get(int alsID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                var obj = _generalService.GenObjectAlias_Get(alsID);
                return Ok(obj);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("tables")]
        public IHttpActionResult Tables(string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                var list = _generalService.GenObjectAlias_Tables(search ?? "");
                return Ok(list);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("columns")]
        public IHttpActionResult Columns(string table, string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                if (string.IsNullOrWhiteSpace(table)) return BadRequest("Tabla requerida");

                var list = _generalService.GenObjectAlias_Columns(table, search ?? "");
                return Ok(list);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}