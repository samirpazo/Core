using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Ionic.Zip;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    public class LgsQuoteController : BaseApiController
    {
        [Authorize]
        [RoutePrefix("api/quote")]
        public class LgsSupplierController : BaseApiController
        {

            private ILogisticsService _logisticsService;

            public LgsSupplierController(ILogisticsService _logisticsService)
            {
                this._logisticsService = _logisticsService;
            }
            [HttpPost]
            [Route("save")]
            public HttpResponseMessage LgsQuoteSave([FromBody] LgsQuoteGroup dtr, int requestID)
            {
                try
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        ReportDocument document;
                        _logisticsService.LgsQuoteGroupSave(dtr);
                        var fStream = new MemoryStream();
                        using (ZipFile fileZip = new ZipFile())
                        {
                            for (var i = 0; i < dtr.Quotes.Count; i++)
                            {
                                DataTableRequest dr = new DataTableRequest();
                                dr.SetFilter(new LgsQuoteCE { QuoID = dtr.Quotes[i].QuoID, SupCode = dtr.Quotes[i].SupCode });
                                document = QuoteRequeriment(dr);
                                fileZip.AddEntry(dtr.Quotes[i].SupCode + ".pdf", CrystalHelper.ReportDocumentToStream(document));
                                // fileZip.Save();

                            }

                            var pushStreamContent = new PushStreamContent((stream, content, context) =>
                            {
                                content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Zip);

                                fileZip.Save(stream);
                                stream.Close();
                            }, MediaTypeNames.Application.Zip);

                            //   fileZip.Save(fStream);
                            //  StreamContent d = new StreamContent(new System.Web.Mvc.FileStreamResult(fStream, MediaTypeNames.Application.Zip).FileStream);
                            //convertir zip a stream
                            var resp = new HttpResponseMessage()
                            {
                                Content = pushStreamContent
                            };
                            //    fStream.Close();
                            resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Zip);
                            resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                            {
                                FileName = "cotizaciones.zip"
                            };
                            resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                            return resp;


                        }
                    }

                    else
                    {
                        var message = string.Format("Archivo no encontrado");
                        return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                    }

                }
                catch (Exception e)
                {
                    var message = string.Format("Archivo no encontrado");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
            }
            [HttpPost]
            [Route("pagination")]
            public IHttpActionResult LgsSupplierPagination([FromBody] DataTableRequest dtr, int requestID)
            {
                try
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);


                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _logisticsService.LgsQuote_P(dtr);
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


            //Generacion de Cotizacion de Documento
            [HttpPost]
            [Route("quotepdf")]
            public HttpResponseMessage ReportQouteRequeriment(DataTableRequest dr, int requestID)
            {
                Stream st = null;
                if (dr != null)
                {
                    ReportDocument report = new ReportDocument();
                    report = QuoteRequeriment(dr);
                    st = CrystalHelper.ReportDocumentToStream(report);
                }
                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, MediaTypeNames.Application.Pdf).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);
                return resp;
            }

            private ReportDocument QuoteRequeriment(DataTableRequest dr)
            {
                try
                {
                    ReportDocument report = new ReportDocument();
                    LgsQuoteCE obj = this._logisticsService.LgsQuote_S(dr);
                    for (int i = 0; i < obj.details.Count; i++)
                    {
                        if (obj.details[i].DerQuantity == 0 || obj.details[i].DerQuantity == null)
                        {
                            obj.details[0].ArtCode = "-";
                            obj.details[0].DerQuantity = 1;
                            obj.details[0].UnitMeasurement = "-";
                        }
                    }
                    report.Load(CrystalDirectoryDev + "rptQuoteRequeriment.rpt");
                    DataSet ds = new DataSet();
                    //
                    List<LgsQuoteCE> requeriment = new List<LgsQuoteCE>();
                    requeriment.Add(obj);

                    DataTable dtAdmonition = CrystalHelper.ConvertToDev<LgsQuoteCE>(requeriment);
                    dtAdmonition.TableName = "Quote";
                    ds.Tables.Add(dtAdmonition);
                    //
                    DataTable dtReport = CrystalHelper.ConvertToDev<LgsQuoteDetailCE>(obj.details);
                    dtReport.TableName = "QuoteDetail";
                    ds.Tables.Add(dtReport);

                    report.SetDataSource(ds);
                    return report;
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }

    }
}
