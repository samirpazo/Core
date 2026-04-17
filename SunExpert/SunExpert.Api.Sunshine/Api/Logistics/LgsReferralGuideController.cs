using CrystalDecisions.CrystalReports.Engine;
using SunExpert.ExternalTrade.ServiceInterface;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.ServiceInterface;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;
using System;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Web;
using System.Web.Http;


namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/referrealguide")]
    public class LgsReferralGuideController : BaseApiController
    {
        private ILogisticsService _logisticsService;
        private readonly IGeneralService _generalService;
        private IExternalTradeService _externalTradeService;
        private ISecurityService _securityService;

        public LgsReferralGuideController(ILogisticsService logisticsService, IGeneralService generalService, IExternalTradeService externalTradeService)
        {
            _logisticsService = logisticsService;
            _generalService = generalService;
            _externalTradeService = externalTradeService;
            _securityService = (ISecurityService)(new SecurityService());
        }

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult LgsReferralGuide_Save(LgsReferralGuide obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_logisticsService.LgsReferralGuide_Save(obj));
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

        #region Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult LgsReferralGuide_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsReferralGuide_P(dtr);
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

        #region detail
        [HttpPost]
        [Route("detail")]
        public IHttpActionResult LgsReferralGuideDetail_L(LgsReferralGuideCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_logisticsService.LgsReferralGuideDetail_L(dtr));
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

        #region relateddocuments
        [HttpPost]
        [Route("relateddocuments")]
        public IHttpActionResult LgsReferralGuideRelatedDocument_List(LgsReferralGuideCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_logisticsService.LgsReferralGuideRelatedDocument_List(dtr));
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

        #region XML
        [HttpPost]
        [Route("generateXml")]
        public IHttpActionResult LgsReferralGuide_generateXml(LgsReferralGuideCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                //
                if (usrCurrent == requestID)
                {
                    if (obj.RegState == 6 || obj.RegState == 4)
                    {
                        var company = _generalService.GenCompany_SearchByRuc(new SunExpert.General.Domain.Customize.GenCompanyCE
                        {
                            CpyRuc = "20329725431"
                        });

                        var details = _logisticsService.LgsReferralGuideDetail_L(obj);
                        foreach (var item in details)
                        {
                            if (string.IsNullOrEmpty(item.RgdDescription))
                            {
                                return BadRequest("La descripcion de Uno de los detalles es vacia.");
                            }

                            if (item.RgdQuantity == 0)
                            {
                                return BadRequest("La cantidad debe ser mayor a 0.");
                            }
                        }
                        var documentsrelation = _logisticsService.LgsReferralGuideRelatedDocument_List(obj);

                        var guide = _logisticsService.LgsReferralGuideGenerateSerieNumber_U(obj);

                        if (string.IsNullOrEmpty(guide.RegNumber))
                        {
                            return BadRequest("Ocurrio un error al generar numero de documento");
                        }

                        XmlSerializerHelper serializerHelper = new XmlSerializerHelper();
                        LgsReferralGuideXmlCE rootXml = new LgsReferralGuideXmlCE();
                        //rootXml.ShemaFacele = "http://facele.pe/docele/schemas/v11/Comprobante";

                        var xml = new ReferralGuideXml();

                        //para que ingrese cuando sea compra
                        if (obj.TypeTransferReason == 3 && (obj.AreID == 9 || obj.AreID == 59))
                        {
                            obj.AreID = 73;
                        }

                        switch (obj.AreID)
                        {
                            case 7:
                                xml = _logisticsService.LgsStructureGuideAT(obj, guide, company, details);
                                break;

                            case 73:
                                xml = _logisticsService.LgsStructureGuideLogistic(obj, guide, company, details);
                                break;

                            case 9:
                                xml = _logisticsService.LgsStructureGuideComex(obj, guide, company, details, documentsrelation);
                                break;
                            default:
                                xml = _logisticsService.LgsStructureGuideAT(obj, guide, company, details);
                                break;
                        }

                        var pathxml = _generalService.GenParameter_Search(new SunExpert.General.Domain.GenParameterFilter { PrmName = "RUTAFILESXMLFORREFERRALGUIDE" });

                        rootXml.ReferralGuideXml = xml;
                        var number = new Random();
                        var isSavedxml = serializerHelper.GenerateAndSave(rootXml, pathxml.PrmValue + guide.RegSerie + "-" + guide.RegNumber + ".xml");

                        //this.ReadXmlFacele(obj, pathxml.PrmValue);

                        if (!isSavedxml)
                        {
                            return BadRequest("Ocurrio un error al intentar generar Xml");
                        }

                        // Actualizar OV en SAP con el número generado, asumiendo que el documento principal es una Orden de Venta
                        //try
                        //{
                        //    var relatedOrder = documentsrelation.FirstOrDefault(x => x.TypeDocument == 1); // 1 is often Sale Order in this context
                        //    if (relatedOrder != null && !string.IsNullOrEmpty(relatedOrder.RdoNumberDocument))
                        //    {
                        //        int docEntry;
                        //        if (int.TryParse(relatedOrder.RdoNumberDocument, out docEntry))
                        //        {
                        //            ExtSaleOrderOVCE updateObj = new ExtSaleOrderOVCE
                        //            {
                        //                DocEntry = docEntry,
                        //                U_SYP_NGUIA = guide.RegSerie + "-" + guide.RegNumber
                        //            };
                        //            var userSAP = _securityService.SecUserSAPCEByUser(new SunExpert.Security.Domain.SecUserSAPCE { UsrID = usrCurrent });
                        //            var waitSync = _externalTradeService.ExtSaleOrder_save(updateObj, userSAP).GetAwaiter().GetResult();
                        //        }
                        //    }
                        //}
                        //catch (Exception ex)
                        //{
                        //    LogHelper.Log(LogTarget.File, ex);
                        //}

                        return Ok(xml);
                    }
                    else
                    {
                        return BadRequest("XML Generado");
                    }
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

        #region PDF
        [HttpPost]
        [Route("showPdf")]
        //  [Authorize]
        public HttpResponseMessage ReportPDF([FromBody] LgsReferralGuideCE obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;
                if (obj != null && requestID > 0)
                {

                    dt = _logisticsService.LgsReferralGuidePDF(obj);
                    //dt = CrystalHelper.ConvertToDev(list);
                    ReportDocument report = new ReportDocument();
                    report.Load(CrystalDirectoryDev + "LgsReferralGuidePdf.rpt");
                    DataSet ds = new DataSet();

                    dt.TableName = "LgsReferralGuidePdf;1";
                    ds.Tables.Add(dt);
                    report.SetDataSource(ds);

                    st = CrystalHelper.ReportDocumentToStream(report);

                    //report.Close();
                    //report.Dispose();
                    //GC.Collect();
                }

                if (st == null)
                {
                    st = new MemoryStream();
                }

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, MediaTypeNames.Application.Pdf).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);
                return resp;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                //throw ex.GetBaseException();
                return Request.CreateResponse(HttpStatusCode.BadRequest, "ocurrio un problema.");
                //return new HttpResponseException("");
            }

        }
        #endregion

        [HttpPost]
        [Route("refresh")]
        //  [Authorize]
        public IHttpActionResult Refresh(int requestID)
        {
            try
            {
                GC.Collect();
                return Ok();
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                return BadRequest("ocurrio un problema.");
            }
        }



        #region actualizar estado segun facele
        [HttpPost]
        [Route("updatestatefacele")]
        public IHttpActionResult updateStateFacele(LgsReferralGuide guide, int requestID, int RegNumber)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var routexml = _generalService.GenParameter_Search(new SunExpert.General.Domain.GenParameterFilter { PrmName = "RUTAFILESXMLFORREFERRALGUIDE" });
                    return Ok(_logisticsService.updateStateFacele(guide, routexml.PrmValue, RegNumber));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }
        }

        #endregion actualizar con estado de sunat
        [HttpPost]
        [Route("updatestatesunat")]
        public IHttpActionResult updateStateSunat(LgsReferralGuide guide, int RegNumber, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_logisticsService.getStatusGuideSunat(guide, RegNumber));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }
        }
        #region MyRegion

        #endregion

        #region Obtener lista para vehiculos
        [HttpPost]
        [Route("vehicles")]
        public IHttpActionResult LgsReferralGuideVehicle_List(LgsReferralGuideCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_logisticsService.LgsReferralGuideVehicle_List(dtr));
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

        #region Obtener lista para conductores
        [HttpPost]
        [Route("drivers")]
        public IHttpActionResult LgsReferralGuideDriver_List(LgsReferralGuideCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_logisticsService.LgsReferralGuideDriver_List(dtr));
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

        [HttpPost]
        [Route("downloadFile")]
        public HttpResponseMessage LgsReferralGuideDocumentFaceleDownload(LgsReferralGuideFilter flt, int requestID)
        {
            try
            {
                if (flt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var file = _logisticsService.downloadGuideFacele(flt);

                        var result = new HttpResponseMessage(HttpStatusCode.OK)
                        {
                            Content = new ByteArrayContent(file.Content)
                        };

                        result.Content.Headers.ContentDisposition =
                            new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                            {
                                FileName = file.FileName
                            };

                        result.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);

                        return result;
                    }
                    else
                        return new HttpResponseMessage(HttpStatusCode.BadRequest)
                        {
                            Content = new StringContent("Credenciales Incorrectas")
                        };
                }
                else
                    return new HttpResponseMessage(HttpStatusCode.BadRequest)
                    {
                        Content = new StringContent("Credenciales Incorrectas")
                    };
            }
            catch (Exception e)
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(e.Message)
                };
            }
        }


        #region Documento pdf de facele
        [HttpPost]
        [Route("urlSunat")]
        public IHttpActionResult LgsReferralGuideDocumentFacele(LgsReferralGuideCE guide, int requestID)
        {
            try
            {
                if (guide != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_logisticsService.getUrlSunatGuideFacele(guide));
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
        [Route("xmlSunat")]
        public HttpResponseMessage LgsReferralGuideXmlFacele(LgsReferralGuideCE guide, int requestID)
        {
            try
            {
                if (guide == null || requestID <= 0)
                    return new HttpResponseMessage(HttpStatusCode.BadRequest)
                    {
                        Content = new StringContent("Parámetros inválidos")
                    };

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return new HttpResponseMessage(HttpStatusCode.BadRequest)
                    {
                        Content = new StringContent("Credenciales incorrectas")
                    };

                byte[] xmlData = _logisticsService.getXmlGuideFacele(guide); // Método devuelve byte[]

                if (xmlData == null || xmlData.Length == 0)
                    return new HttpResponseMessage(HttpStatusCode.NotFound)
                    {
                        Content = new StringContent("No se encontró el XML")
                    };

                // Crear la respuesta con el XML en formato binario
                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(xmlData)
                };
                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = $"Guia-{guide.RegSerie}-{guide.RegNumber}.xml"
                };

                return response;

            }
            catch (Exception e)
            {
                return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent(e.Message)
                };
            }
        }
        #endregion
    }
}
