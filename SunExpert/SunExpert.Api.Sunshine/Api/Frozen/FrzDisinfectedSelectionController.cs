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
    [RoutePrefix("api/disinfectedselection")]
    public class FrzDisinfectedSelectionController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzDisinfectedSelectionController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        #region Paginar
        [HttpPost]
        [Route("paginationD")]
        public IHttpActionResult FrzDisinfectedSelection_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzDisinfectedSelection_P(dtr);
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


        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzDisinfectedSelection_Save(FrzDisinfectedSelection obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDisinfectedSelection_Save(obj));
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


        #region Listar lotes recepcionados y calibrados
        [HttpPost]
        [Route("lotreceptioncalibratedlist")]
        public IHttpActionResult FrzLotReceptionCalibrated_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzLotReceptionCalibrated_L());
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


        #region Paginar todas las parihuelas que estan siendo calibradas ahora
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzLotProdCalibratedSupply_PagToday([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzLotProdCalibratedSupply_PagToday(dtr);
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


        #region List
        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzDisinfectedSelection_L(FrzDisinfectedSelectionCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDisinfectedSelection_L(obj));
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


        #region ReportePdf
        [HttpPost]
        [Route("reportpdf")]
        public HttpResponseMessage FrzDisinfectedSelection_ReportPdf(FrzDisinfectedSelectionCE dr, int requestID)
        {
            Stream st = null;
            if (dr != null)
            {
                ReportDocument report = new ReportDocument();
                report = DataDisinfectedReport(dr);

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


        #region Obtener los datos para el PDF
        private ReportDocument DataDisinfectedReport(FrzDisinfectedSelectionCE dr)
        {
            try
            {
                FrzDisinfectedSelectionHeadReportCE obj = new FrzDisinfectedSelectionHeadReportCE();
                obj = _frozenProductionService.FrzDisinfectedSelection_ReportPdf(dr);

                if (obj == null)
                {
                    return null;
                }

                ReportDocument report = new ReportDocument();
                report.Load(CrystalDirectoryDev + "FrzDisinfectionSelectionFormat.rpt");
                DataSet ds = new DataSet();

                List<FrzDisinfectedSelectionHeadReportCE> listDisinfectedHead = new List<FrzDisinfectedSelectionHeadReportCE>();
                listDisinfectedHead.Add(obj);

                DataTable dtDisinfectedHead = CrystalHelper.ConvertToDev(listDisinfectedHead);
                dtDisinfectedHead.TableName = "FrzDisinfectedSelection_ReportFormatHeadPdf;1";
                ds.Tables.Add(dtDisinfectedHead);

                DataTable dtDisinfectedDetail = CrystalHelper.ConvertToDev(obj.details);
                dtDisinfectedDetail.TableName = "FrzDisinfectedSelection_ReportFormatPdf;1";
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