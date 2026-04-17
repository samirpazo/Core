using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/AsignmentSuperviceForeman")]
    public class AsignmentSuperviceForemanController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;
        public AsignmentSuperviceForemanController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasAsignmentSuperviceForemanPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasAsignmentSuperviceForeman_P(dtr);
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
        [Route("saveS")]
        public IHttpActionResult TasAsignmentSuperviceForema_Save(List<TasAsignmentSuperviceForeman> obj, int requestID)
        {
            try
            {
                if (obj != null && requestID >= 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    var valor = obj.First();
                    valor.UsrCreateID = usrCurrent;
                    if (usrCurrent == requestID)
                    {
                        _technicalAssistanceService.TasAsignmentSuperviceForema_Save(obj);
                        return Ok();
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
        [Route("listworkers")]
        public IHttpActionResult Workers_List(int AsfID, string Search, int requestID)
        {
            try
            {
                if (AsfID != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<TasAsignmentSuperviceForemanCE> dta = _technicalAssistanceService.Workers_List(AsfID, Search);
                        return Ok(dta);
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }

        }

    }
}
