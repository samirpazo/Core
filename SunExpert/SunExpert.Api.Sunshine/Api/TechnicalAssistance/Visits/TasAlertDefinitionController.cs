using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance.Visits
{
    // DTO para evaluar fórmulas con múltiples variables
    public class TasFormulaMapBody
    {
        public string formula { get; set; }
        public Dictionary<string, string> values { get; set; }
    }

    [Authorize]
    [RoutePrefix("api/tasalertdefinition")]
    public class TasAlertDefinitionController : BaseApiController
    {
        private readonly ITechnicalAssistanceService _service;
        public TasAlertDefinitionController(ITechnicalAssistanceService service)
        {
            _service = service;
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

                var dta = _service.TasAlertDefinition_P(dtr);
                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult Save([FromBody] TasAlertDefinition obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                var saved = _service.TasAlertDefinition_S(obj);
                return Ok(saved);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("get")]
        public IHttpActionResult Get(int aldID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                var obj = _service.TasAlertDefinition_Get(aldID);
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

                var list = _service.TasAlertDefinition_Tables(search ?? "");
                return Ok(list);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("columns")]
        public IHttpActionResult Columns(string table, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                if (string.IsNullOrWhiteSpace(table)) return BadRequest("Tabla requerida");

                var list = _service.TasAlertDefinition_Columns(table);
                return Ok(list);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("validate")]
        public IHttpActionResult ValidateFormula(string formula, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                bool ok = _service.TasAlertDefinition_Validate(formula);
                return Ok(new { isValid = ok });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("test")]
        public IHttpActionResult TestFormula(string formula, string val, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                var result = _service.TasAlertDefinition_Evaluate(formula, val);
                return Ok(new { result });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("test-map")]
        public IHttpActionResult TestFormulaMap([FromBody] TasFormulaMapBody body, int requestID)
        {
            try
            {
                if (body == null) return BadRequest("Parámetros inválidos");
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                if (string.IsNullOrWhiteSpace(body.formula)) return BadRequest("Fórmula requerida");

                var values = body.values ?? new Dictionary<string, string>();
                var result = _service.TasAlertDefinition_EvaluateMap(values, body.formula);
                return Ok(new { result });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
