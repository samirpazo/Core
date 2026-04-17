//using Microsoft.Office.Interop.Word;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/TasParamTypeMaterial")]
    public class TasParamTypeMaterialController : BaseApiController
    {
        private readonly ITechnicalAssistanceService _technicalAssistanceService;

        public TasParamTypeMaterialController(ITechnicalAssistanceService technicalAssistanceService)
        {
            this._technicalAssistanceService = technicalAssistanceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasParamTypeMaterial_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasParamTypeMaterial_P(dtr);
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
        public IHttpActionResult TasParamTypeMaterial_S(TasParamTypeMaterial obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasParamTypeMaterial_S(obj));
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
        [Route("list")]
        public IHttpActionResult TasParamTypeMaterial_L(TasParamTypeMaterialFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<TasParamTypeMaterialCE> dta = _technicalAssistanceService.TasParamTypeMaterial_L(obj);
                    return Ok(dta);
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