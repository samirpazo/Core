using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.Service.Functions;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/entrymaterialraw")]
    public class EntryMaterialRawController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public EntryMaterialRawController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfEntryMaterialRaw_R(PrfEntryMaterialRawFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfEntryMaterialRawCE> list = _freshProductionService.PrfEntryMaterialRaw_R(obj);
                    return Ok(list);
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


        #region Generar excel de reporte de PrePacking
        [HttpPost]
        [Route("PrfEntryMaterialRawDownload")]
        public HttpResponseMessage PrfEntryMaterialRawDownload_R(List<PrfEntryMaterialRawCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = ConvertToDataTable.ToDataTable(obj);

                    fileName = "REPORTE DE INGRESO DE MATERIA PRIMA - PLANTA FRESCOS ";
                    filter = "";
                }
                else
                {
                    dt = new DataTable();
                }

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception e)
            {
                throw e.GetBaseException();

            }
        }
        #endregion

    }
}