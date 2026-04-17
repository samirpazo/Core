using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.ServiceInterface;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/TasTransportPaymentRecord")]
    public class TasTransportPaymentRecordController : BaseApiController
    {

        private ITechnicalAssistanceService _technicalAsistanceService;
        private ILogisticsService _logisticsService;
        public TasTransportPaymentRecordController(ITechnicalAssistanceService _technicalAssistanceServis, ILogisticsService logisticsService)
        {
            this._technicalAsistanceService = _technicalAssistanceServis;
            this._logisticsService = logisticsService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasTransportPaymentRecord_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _technicalAsistanceService.TasTransportPaymentRecord_P(dtr);
                        return Ok(da);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Sin Datos");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasTransportPaymentRecord_S(TasTransportPaymentRecord obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_technicalAsistanceService.TasTransportPaymentRecord_S(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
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
        [Route("saveMassive")]
        public IHttpActionResult TasTransportPaymentRecord_Massive(List<TasTransportPaymentRecord> obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_technicalAsistanceService.TasTransportPaymentRecord_Massive(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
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
        [Route("savePDFGuia")]
        public IHttpActionResult TasTransportSavePDFGuia(string PymReferralGuide, int requestID)
        {
            try
            {
                var parts = PymReferralGuide.Split('-');
                if (parts.Length != 2)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Formato del nombre de guía inválido " + PymReferralGuide,
                        fileName = ""
                    });
                }

                var ruta = ParameterDev.RutaAnexosSAP;
                var filePath = Path.Combine(ruta, $"{PymReferralGuide}.pdf");

                if (File.Exists(filePath))
                {
                    return Ok(new
                    {
                        success = true,
                        message = "PDF ya existe en " + ruta,
                        fileName = $"{PymReferralGuide}.pdf"
                    });
                }

                var flt = new LgsReferralGuideFilter
                {
                    RegSerie = parts[0],
                    RegNumber = parts[1],
                    RegFileExtencion = "pdf",
                    Format = 0 //PDF
                };

                var file = _logisticsService.downloadGuideFacele(flt);
                if (file == null || file.Content == null || file.Content.Length == 0)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No se pudo obtener el archivo desde Facele",
                        fileName = ""
                    });
                }


                var path = Path.Combine(ruta, $"{PymReferralGuide}.pdf");
                File.WriteAllBytes(path, file.Content);

                return Ok(new
                {
                    success = true,
                    message = "PDF almacenado en " + ruta,
                    fileName = file.FileName
                });
            }
            catch (Exception e)
            {
                //return BadRequest(e.GetBaseException().Message);
                return Ok(new
                {
                    success = false,
                    message = "No se pudo obtener el archivo PDF " + e.GetBaseException().Message,
                    fileName = ""
                });
            }
        }

        [HttpPost]
        [Route("createZipPDFAnexos")]
        public IHttpActionResult createZipPDFAnexos(List<string> guias)
        {
            try
            {
                if (guias == null || !guias.Any())
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Lista de serie de Guías vacía"
                    });
                }

                var rutaBase = ParameterDev.RutaAnexosSAP;

                var memoryStream = new MemoryStream();
                bool hayArchivos = false;

                using (var zip = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var guia in guias)
                    {
                        var filePath = Path.Combine(rutaBase, $"{guia}.pdf");

                        if (!File.Exists(filePath))
                            continue;

                        hayArchivos = true;
                        var fileBytes = File.ReadAllBytes(filePath);
                        var entry = zip.CreateEntry($"{guia}.pdf");

                        using (var entryStream = entry.Open())
                        {
                            entryStream.Write(fileBytes, 0, fileBytes.Length);
                        }
                    }
                }

                if (!hayArchivos)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No se encontraron archivos relacionados para anexar"
                    });
                }

                memoryStream.Position = 0;

                var result = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(memoryStream.ToArray())
                };

                result.Content.Headers.ContentDisposition =
                    new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                    {
                        FileName = "Guias.zip"
                    };

                result.Content.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue("application/zip");

                return ResponseMessage(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
                //return Ok(new
                //{
                //    success = false,
                //    message = e.GetBaseException().Message
                //});
            }
        }
    }
}