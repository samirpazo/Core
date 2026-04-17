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
    [RoutePrefix("api/disinfectedpallet")]
    public class FrzDisinfectedPalletController : BaseApiController
    {

        private IFrozenProductionService _frozenProductionService;

        public FrzDisinfectedPalletController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzDisinfectedPallet_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzDisinfectedPallet_P(dtr);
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
        [Route("paginationselection")]
        public IHttpActionResult FrzDisinfectedPalletSelection_P(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzDisinfectedPalletSelection_P());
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
        [Route("list")]
        public IHttpActionResult FrzDisinfectedPallet_List(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzDisinfectedPallet_List());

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
        public IHttpActionResult FrzDisinfectedPallet_Save(FrzDisinfectedPallet obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDisinfectedPallet_Save(obj));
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
        [Route("saveselection")]
        public IHttpActionResult FrzDisinfectedPalletSelection_I(FrzDisinfectedPallet obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDisinfectedPalletSelection_I(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        #region ReportePdf
        [HttpPost]
        [Route("reportpdf")]
        public HttpResponseMessage FrzDisinfectedPalletSelection_ReportPdf(FrzDisinfectedPalletCE dr, int requestID)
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
        private ReportDocument DataDisinfectedReport(FrzDisinfectedPalletCE dr)
        {
            try
            {
                FrzDisinfectedPalletSelectionHeadReportCE obj = new FrzDisinfectedPalletSelectionHeadReportCE();
                obj = _frozenProductionService.FrzDisinfectedPalletSelection_ReportPdf(dr);

                if (obj == null)
                {
                    return null;
                }

                ReportDocument report = new ReportDocument();
                report.Load(CrystalDirectoryDev + "FrzDisinfectionPalletSelection2.rpt");
                DataSet ds = new DataSet();

                List<FrzDisinfectedPalletSelectionHeadReportCE> listDisinfectedHead = new List<FrzDisinfectedPalletSelectionHeadReportCE>();
                listDisinfectedHead.Add(obj);

                DataTable dtDisinfectedHead = CrystalHelper.ConvertToDev(listDisinfectedHead);
                dtDisinfectedHead.TableName = "FrzDisinfectedPalletSelection_ReportFormatHeadPdf;1";
                ds.Tables.Add(dtDisinfectedHead);

                DataTable dtDisinfectedDetail = CrystalHelper.ConvertToDev(obj.details);
                dtDisinfectedDetail.TableName = "FrzDisinfectedPalletSelection_ReportFormatPdf;1";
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