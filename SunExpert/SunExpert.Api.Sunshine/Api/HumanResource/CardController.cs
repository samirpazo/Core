using CrystalDecisions.CrystalReports.Engine;
using SunExpert.Api.Sunshine.Api.HumanResource.HumanResourceRequest;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Threading.Tasks;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    public class CardController : BaseApiController
    {

        IHumanResourceService _humanresourceService;
        private static readonly string ApiBaseUrlPrinter = ConfigurationManager.AppSettings["LEGACY_PRINT_API_BASEURL"];

        public CardController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }
        [HttpPost]
        [Route("api/humanresource/card/pagination")]

        public IHttpActionResult HmnCardByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    HmnCardCE obj = dtr.GetFilter<HmnCardCE>();

                    DataTableAdapter dta = _humanresourceService.HmnCardByPagination(dtr, obj);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("api/humanresource/card/save")]
        //  [Authorize]
        public HttpResponseMessage HmnCardSave(List<HmnCardCE> dtr)
        {
            try
            {
                HmnCard obj;
                List<HmnCard> list = new List<HmnCard>();

                foreach (var i in dtr)
                {
                    obj = new HmnCard()
                    {
                        CrdID = i.CrdID,
                        TypeCard = i.TypeCard,
                        CrdDocumentNumber = i.CrdDocumentNumber,
                        CrdVersion = i.CrdVersion,
                        TypeCode = i.TypeCode,
                        CrdCode = i.CrdCode,
                        NtpID = i.NtpID,
                        CtmID = i.CtmID,
                        UsrAssignmentID = i.UsrAssignmentID,
                        UsrCreateID = i.UsrCreateID,
                        UsrUpdateID = i.UsrUpdateID

                    };
                    list.Add(obj);
                }

                List<HmnCard> dta = _humanresourceService.HmnCardSave(list);
                string code = this.ParameterDev.CaracterCodigoQR;
                string QRString;
                for (var i = 0; i < dtr.Count; i++)
                {
                    dtr[i].CrdVersion = dtr[i].CrdVersion == 1 ? (byte)1 : (byte)(dtr[i].CrdVersion + 1);
                    QRString = dtr[i].PrsDocumentNumber + code + dtr[i].TypeCard + code + dtr[i].CrdVersion + code + dtr[i].NtpID + code + dtr[i].NtpSurname.Replace("Ñ", "N") + code + dtr[i].NtpName.Replace("Ñ", "N");
                    Brush color = Brushes.Black;
                    Brush background = Brushes.White;
                    dtr[i].QRCode = QRHelper.ConvertQRCode(QRString, color, background);
                    Image img = Image.FromFile(dtr[i].WorkerPhoto);
                    dtr[i].photo = dtr[i].TypePersonDocument == 0 ? File.ReadAllBytes(dtr[i].WorkerPhoto) : QRHelper.ConvertImageRound(img, Color.White);

                }

                ReportDocument report = new ReportDocument();
                report.Load(CrystalDirectoryDev + "rptCardWorker.rpt");
                DataSet ds = new DataSet();
                DataTable dt = CrystalHelper.ConvertToDev(dtr);
                dt.TableName = "CardWorker";
                ds.Tables.Add(dt);
                report.SetDataSource(ds);
                Stream st = CrystalHelper.ReportDocumentToStream(report);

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
            }
        }
        [HttpPost]
        [Route("api/humanresource/card/print-physical")]
        public async Task<IHttpActionResult> HmnCardPrintPhysical()
        {
            try
            {
                // Verificar que sea multipart/form-data
                if (!Request.Content.IsMimeMultipartContent())
                {
                    return BadRequest("Debe enviar multipart/form-data");
                }

                // Leer el FormData
                var provider = new MultipartMemoryStreamProvider();
                await Request.Content.ReadAsMultipartAsync(provider);

                // Extraer datos
                var printerName = GetFormValue(provider, "PrinterName") ?? "Evolis Primacy 2";
                var cards = new List<FotocheckCard>();

                // Agrupar archivos por índice
                var filesByIndex = new Dictionary<int, FotocheckCard>();

                foreach (var content in provider.Contents)
                {
                    var fieldName = content.Headers.ContentDisposition.Name?.Trim('"');

                    if (string.IsNullOrEmpty(fieldName))
                        continue;

                    // Ejemplo: Cards[0].PrsDocumentNumber o Cards[0].FrontImage
                    if (fieldName.StartsWith("Cards["))
                    {
                        var indexStart = fieldName.IndexOf('[') + 1;
                        var indexEnd = fieldName.IndexOf(']');
                        var index = int.Parse(fieldName.Substring(indexStart, indexEnd - indexStart));

                        var propertyName = fieldName.Substring(indexEnd + 2); // Después de "].

                        if (!filesByIndex.ContainsKey(index))
                        {
                            filesByIndex[index] = new FotocheckCard();
                        }

                        switch (propertyName)
                        {
                            case "PrsDocumentNumber":
                                filesByIndex[index].PrsDocumentNumber = await content.ReadAsStringAsync();
                                break;

                            case "FrontImage":
                                var frontBytes = await content.ReadAsByteArrayAsync();
                                filesByIndex[index].FrontImage = Convert.ToBase64String(frontBytes);
                                break;

                            case "BackImage":
                                var backBytes = await content.ReadAsByteArrayAsync();
                                filesByIndex[index].BackImage = Convert.ToBase64String(backBytes);
                                break;
                        }
                    }
                }

                // Convertir a lista ordenada
                cards = filesByIndex.OrderBy(x => x.Key).Select(x => x.Value).ToList();

                // Crear request para el servicio de impresión
                var request = new PrintPhysicalRequest
                {
                    Cards = cards,
                    PrinterName = printerName
                };

                var url = $"{ApiBaseUrlPrinter}print-physical";

                // 🔥 Dispara el proceso de impresión de forma asíncrona
                _ = Task.Run(async () =>
                {
                    try
                    {
                        var client = new HttpClient();
                        await client.PostAsJsonAsync(url, request);
                    }
                    catch (Exception ex)
                    {
                        // Log opcional
                        Console.WriteLine("Error en impresión async: " + ex.Message);
                    }
                });

                // 🔥 Responde inmediatamente al frontend
                return Ok(new
                {
                    status = 200,
                    success = true,
                    message = $"Solicitud de {cards.Count} tarjeta(s) enviada a la impresora {printerName}"
                });
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        /// <summary>
        /// Helper para extraer valores de texto del FormData
        /// </summary>
        private string GetFormValue(MultipartMemoryStreamProvider provider, string key)
        {
            var content = provider.Contents.FirstOrDefault(c =>
                c.Headers.ContentDisposition.Name?.Trim('"') == key);

            return content?.ReadAsStringAsync().Result;
        }
    }
}
