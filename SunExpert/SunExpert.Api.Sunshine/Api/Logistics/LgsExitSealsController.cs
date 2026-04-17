using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.ServiceInterface;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using System.Data;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/ExitSeals")]
    public class LgsExitSealsController : BaseApiController
    {
        private ILogisticsService _logisticsService;

        public LgsExitSealsController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult LgsExitSeals_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _logisticsService.LgsExitSeals_P(dtr);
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
        public IHttpActionResult LgsExitSeals_S([FromBody] LgsExitSeals obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _logisticsService.LgsExitSeals_S(obj);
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
        [Route("excel")]
        public HttpResponseMessage excel(LgsExitSealsFilter obj, int requestID)
        {
            DataTable dt = null;
            string fileName = "";
            string filter = "";

            dt = _logisticsService.LgsExitSeals_Excel(obj);
            fileName = "Salida de Kit de Seguridad";
            filter = "Detalle de salida de Kit de Seguridad";

            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;
        }
    }
}