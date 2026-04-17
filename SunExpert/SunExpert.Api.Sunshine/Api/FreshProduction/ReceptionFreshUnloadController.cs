using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/receptionfreshunload")]
    public class ReceptionFreshUnloadController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public ReceptionFreshUnloadController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        #region pagination
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfReceptionFreshUnload_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _freshProductionService.PrfReceptionFreshUnload_P(dtr);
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
        #endregion



        #region save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfReceptionFreshUnload_Save(PrfReceptionFreshUnload obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfReceptionFreshUnload_Save(obj);
                    return Ok();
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
        [Route("saveStop")]
        public IHttpActionResult PrfReceptionFreshUnloadStop_Save(PrfReceptionFreshUnloadStop obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfReceptionFreshUnloadStop_Save(obj);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }



        #endregion

        #region - obtener flujo de un camion por numero de guia
        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfReceptionFreshUnload_L(PrfReceptionFreshUnloadFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfReceptionFreshUnload_L(obj));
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
        #endregion


        #region - verificar si la reception ya tiene un inicio de descarga
        [HttpPost]
        [Route("searchbyrcfid")]
        public IHttpActionResult PrfReceptionFreshUnload_SearchByRcfID(int RcfID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfReceptionFreshUnload_SearchByRcfID(RcfID));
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
        #endregion

        #region Reception Unload - Cargar Guia de Remision + Placa

        [HttpPost]
        [Route("getReferralGuide")]
        public IHttpActionResult PrfReceptionUnloadGuide_L([FromBody] PrfReceptionUnloadGuideCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfReceptionUnloadGuideCE> dta = _freshProductionService.PrfReceptionUnloadGuide_L(obj);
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
        #endregion


        #region Parada de Cuadrillas
        [HttpPost]
        [Route("unloadStop")]
        public IHttpActionResult PrfReceptionFreshStopUnload_S(PrfReceptionFreshUnloadStop obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfReceptionFreshStopUnload_S(obj);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion



        #region convertir a excel los datos para exportar flujo de camion
        [HttpPost]
        [Route("convertexcel")]
        public HttpResponseMessage PrfReceptionFreshUnload_ConvertExcel(List<PrfReceptionFreshUnloadExcelCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    //dt = ConvertToDataTable.ToDataTable(obj);
                    dt = CrystalHelper.ConvertToDev(obj);

                    fileName = "Reporte de Flujo de camiones";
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
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }
        #endregion


        #region - convertir a PDF para los datos de flujo de camion
        [HttpPost]
        [Route("converterpdf")]
        public HttpResponseMessage PrfReceptionFreshUnload_ConverterPdf(PrfReceptionFreshUnloadFilter obj, int requestID)
        {
            try
            {
                //DataTable dt = null;
                //Stream st = null;


                //_freshProductionService.PrfReceptionFreshUnload_L(obj);
                DataTable dt = CrystalHelper.ConvertToDev(_freshProductionService.PrfReceptionFreshUnload_L(obj));

                ReportDocument fil = new ReportDocument();
                fil.Load(this.CrystalDirectoryDev + "PrfReportTruckFlow.rpt");
                DataSet ds = new DataSet();

                dt.TableName = "PrfReceptionFreshUnload_L;1";
                ds.Tables.Add(dt);
                fil.SetDataSource(ds);

                fil.SetParameterValue("@DateBegin", obj.DateBegin);
                fil.SetParameterValue("@DateEnd", obj.DateEnd);
                fil.SetParameterValue("@TypeTurn", obj.TypeTurn);
                fil.SetParameterValue("@GUIA", obj.guia);

                Stream st = CrystalHelper.ReportDocumentToStream(fil);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };

                resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);
                //resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                //resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                //{
                //    FileName = "LetterTemperature"
                //};
                //resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;

            }
            catch (Exception ex)
            {

                throw ex.GetBaseException();
            }
        }
        #endregion


        [HttpPost]
        [Route("getNumberPersonGang")]
        public IHttpActionResult PrfReceptionUnloadGuide_GetNumberPersonByGang(int ataID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var dta = _freshProductionService.PrfReceptionUnloadGuide_GetNumberPersonByGang(ataID);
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
    }
}