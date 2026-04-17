using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/TasWeeklyProjection")]
    public class TasWeeklyProjectionController : BaseApiController
    {
        //Actualizado Eli 
        private ITechnicalAssistanceService _technicalAssistanceService;

        public TasWeeklyProjectionController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasWeeklyProjectionPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasWeeklyProjection_P(dtr);
                        return Ok(dta);
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasWeeklyProjection_Save(TasWeeklyProjection obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasWeeklyProjection_Save(obj));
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

        [HttpGet]
        [Route("real-vs-expected")]
        public IHttpActionResult TasWeeklyProjection_RealvsExpected(int requestID, int? CmaID = null, int? FltID = null, int? Year = null)
        {
            try
            {
                var usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return Unauthorized();

                return Ok(_technicalAssistanceService.TasWeeklyProjection_RealVsExpected(CmaID,FltID,Year));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("listSuperviceFilter")]
        public IHttpActionResult FilterSupervice_List(string DocumentNumber, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    TasAsignmentSuperviceForemanCE dta = _technicalAssistanceService.FilterSupervice_List(DocumentNumber);
                    return Ok(dta);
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
        [Route("saveList")]
        public IHttpActionResult TasWeeklyProjection_SaveList(List<TasWeeklyProjection> list, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasWeeklyProjection_SaveList(list));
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

        #region Encargado de Reporte en excel
        //inicio ingrid
        [HttpPost]
        [Route("reportExcel")]
        //  [Authorize]
        public HttpResponseMessage ReportExcel(DataTableRequest cmp, int requestID)
        {

            DataTable table = null;
            string fileName = "";
            string filter = "";

            if (cmp != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    table = _technicalAssistanceService.TasWeeklyProjectionReportExcel(cmp);
                    fileName = "Lotes de Proyecciones Semanales";
                    filter = "Reporte de proyecciones y Ajustes";

                }
            }
            else
            {
                table = new DataTable();
            }
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(table, fileName, filter).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;
        }


        [HttpGet]
        [Route("TasWeeklyProjectionLoteCampaign")]
        public IHttpActionResult TasWeeklyProjection_LoteCampaign(int FltID, int CmaID, int requestID)
        {
            try
            {
                var usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return Unauthorized();

                return Ok(_technicalAssistanceService.TasWeeklyProjection_LoteCampaign(FltID, CmaID));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        //fin ingrid
        #endregion


    }
}