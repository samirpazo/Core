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
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/washselection")]
    public class FrzWashSelectionController : BaseApiController
    {

        #region Constructor
        private IFrozenProductionService _frozenProductionService;

        public FrzWashSelectionController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }
        #endregion


        #region Paginar
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzWashSelection_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzWashSelection_P(dtr);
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


        #region Listar todos los lotes que estan siendo calibrados
        [HttpPost]
        [Route("lotcalibratedtoday")]
        public IHttpActionResult FrzWashSelection_LotCalibratedToday(FrzWashSelectionCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var obcal = _frozenProductionService.FrzWashSelection_LotCalibratedToday(obj);
                        return Ok(obcal);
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


        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzWashSelection_Save(FrzWashSelection obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzWashSelection_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        #region Reporte PDF
        [HttpPost]
        [Route("reportpdf")]
        public HttpResponseMessage FrzWashSelection_ReportPdfHead(FrzWashSelectionCE dr, int requestID)
        {
            Stream st = null;
            if (dr != null)
            {
                ReportDocument report = new ReportDocument();
                report = DataWashReport(dr);

                if (report == null)
                {
                    return new HttpResponseMessage(System.Net.HttpStatusCode.BadRequest);
                }
                st = CrystalHelper.ReportDocumentToStream(report);
            }

            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, MediaTypeNames.Application.Pdf).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);
            return resp;
        }
        #endregion

        #region Reporte PDF - Detalles
        private ReportDocument DataWashReport(FrzWashSelectionCE dr)
        {
            try
            {
                FrzWashSelectionHeadReportCE obj = new FrzWashSelectionHeadReportCE();
                obj = _frozenProductionService.FrzWashSelection_ReportPdf(dr);

                if (obj == null)
                {
                    return null;
                }

                ReportDocument report = new ReportDocument();
                report.Load(CrystalDirectoryDev + "FrzWashSelection.rpt");
                DataSet ds = new DataSet();

                List<FrzWashSelectionHeadReportCE> listDisinfectedHead = new List<FrzWashSelectionHeadReportCE>();
                listDisinfectedHead.Add(obj);

                DataTable dtDisinfectedHead = CrystalHelper.ConvertToDev(listDisinfectedHead);
                dtDisinfectedHead.TableName = "FrzWashSelection_ReportPdfHead;1";
                ds.Tables.Add(dtDisinfectedHead);

                DataTable dtDisinfectedDetail = CrystalHelper.ConvertToDev(obj.details);
                dtDisinfectedDetail.TableName = "FrzWashSelection_ReportPrfDetail;1";
                ds.Tables.Add(dtDisinfectedDetail);

                report.SetDataSource(ds);
                return report;

            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

    }
}