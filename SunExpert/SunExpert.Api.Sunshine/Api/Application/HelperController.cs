using Aspose.Pdf.Operators;
using Ionic.Zip;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using ZipFile = Ionic.Zip.ZipFile;

namespace SunExpert.Api.Sunshine.Api.Application
{
    [Authorize]
    [RoutePrefix("api/helper")]
    public class HelperController : BaseApiController
    {
        private IGeneralService _generalService;

        private static readonly string ROOT_API_PYTHON = ConfigurationManager.AppSettings["ROOT_API_PYTHON"];
        public HelperController(IGenParameterSystemService parameterService
                                , IGeneralService generalService) : base(parameterService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("download")]
        //  [Authorize]
        public HttpResponseMessage attach(string path, int requestID)
        {
            try
            {
                path = this.ParameterDev.RutaAnexosSAP + path;
                FileInfo fi = new FileInfo((path));

                if (!fi.Exists)
                {
                    var message = string.Format("Archivo no encontrado");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
                Stream st = null;
                FileStream fStream = new FileStream(path, FileMode.Open);

                // var ext = Path.GetFileNameWithoutExtension(fi.Name);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(fStream, "application/x-www-form-urlencoded").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = fi.Name
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;

            }
            catch (Exception ex)
            {
                var message = string.Format("Archivo no encontrado");
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }

        }

        [HttpGet]

        [Route("HelperWorkerPhoto")]
        public HttpResponseMessage GetHelperWorkerPhoto(string PrsDocumentNumber, int requestID)
        {
            FileStream fs;
            string pathPhoto;
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string Userpng = Path.Combine(basePath, "Images", "User.png");
            if (PrsDocumentNumber != null && PrsDocumentNumber.Length > 0 && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    pathPhoto = ParameterDev.RutaFotosPersonal + PrsDocumentNumber + ".jpg";

                    if (File.Exists(pathPhoto))
                        fs = new FileStream(pathPhoto, FileMode.Open);
                    else
                        fs = new FileStream(Userpng, FileMode.Open);
                }
                else
                    fs = new FileStream(Userpng, FileMode.Open);
                //fs = new FileStream(ConfigurationManager.AppSettings["PATH_IMAGES"] + "User.png", FileMode.Open);
            }
            else
                fs = new FileStream(Userpng, FileMode.Open);
            //fs = new FileStream(ConfigurationManager.AppSettings["PATH_IMAGES"] + "User.png", FileMode.Open);


            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(fs)
            };

            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("image/jpg");

            return resp;
        }

        [HttpGet]
        [Route("HelperPhotoBase64")]
        public HttpResponseMessage GetHelperPhotoBase64(string PrsDocumentNumber, int requestID)
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string Userpng = Path.Combine(basePath, "Images", "User.png");
            string pathPhoto = Userpng; // Valor por defecto

            // Verificar si los parámetros son válidos
            if (!string.IsNullOrEmpty(PrsDocumentNumber) && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    // Construir la ruta a la foto personal
                    pathPhoto = Path.Combine(ParameterDev.RutaFotosPersonal, PrsDocumentNumber + ".jpg");

                    if (!File.Exists(pathPhoto))
                    {
                        // Si la foto no existe, usar la imagen por defecto
                        pathPhoto = Userpng;
                    }
                }
                else
                {
                    // Usar la imagen por defecto si el ID del usuario no coincide
                    pathPhoto = Userpng;
                }
            }

            // Asegurarse de que el archivo exista antes de procesarlo
            if (!File.Exists(pathPhoto))
            {
                pathPhoto = Userpng; // En caso de no encontrarse, usar la imagen por defecto
            }

            try
            {
                // Leer la imagen como un array de bytes
                byte[] imageBytes = File.ReadAllBytes(pathPhoto);

                // Convertir la imagen en Base64
                string base64Image = Convert.ToBase64String(imageBytes);

                // Crear la respuesta HTTP
                var resp = new HttpResponseMessage()
                {
                    Content = new StringContent(base64Image)
                };

                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("text/plain"); // Tipo de contenido como texto

                return resp;
            }
            catch (Exception ex)
            {
                // Log de error y devolver un código 500 si no se puede procesar la imagen
                // Log(ex.Message);
                var errorResponse = new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent("No se pudo convertir la foto en Base64. Por favor, inténtelo más tarde.")
                };
                return errorResponse;
            }
        }


        [HttpPost]
        [Route("HelperPhotoBase64SinColID")]
        [AllowAnonymous]
        public async Task<HttpResponseMessage> HelperPhotoBase64SinColID([FromBody] PhotoRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.ImageBase64))
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "No se recibió imagen");

                // 1. PRIMERO VERIFICAR ESTADO DEL MICROSERVICIO
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);

                    try
                    {
                        // Verificar estado del servicio
                        var healthResponse = await client.GetAsync("http://127.0.0.1:5000/system_status");
                        if (healthResponse.IsSuccessStatusCode)
                        {
                            var healthContent = await healthResponse.Content.ReadAsStringAsync();
                            var healthData = JsonConvert.DeserializeObject<JObject>(healthContent);

                            // Verificar si el servicio está sobrecargado
                            var queueSize = healthData["service"]?["current_queue"]?.Value<int>() ?? 0;
                            var maxQueueSize = healthData["service"]?["max_queue_size"]?.Value<int>() ?? 0;
                            var cpuPercent = healthData["system"]?["cpu_percent"]?.Value<double>() ?? 0;
                            var ramPercent = healthData["system"]?["ram_percent"]?.Value<double>() ?? 0;

                            // Umbrales de sobrecarga (ajustables)
                            bool isOverloaded = queueSize >= maxQueueSize * 0.8 || // 80% de la cola llena
                                               cpuPercent > 80 ||                  // CPU > 80%
                                               ramPercent > 80;                    // RAM > 80%

                            if (isOverloaded)
                            {
                                return Request.CreateResponse(HttpStatusCode.ServiceUnavailable,
                                    new
                                    {
                                        success = false,
                                        message = "Servidor de reconocimiento facial sobrecargado",
                                        details = $"Intente nuevamente en unos momentos. (Cola: {queueSize}/{maxQueueSize}, CPU: {cpuPercent}%, RAM: {ramPercent}%)",
                                        queue_size = queueSize,
                                        max_queue = maxQueueSize,
                                        cpu_usage = cpuPercent,
                                        ram_usage = ramPercent
                                    });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Si no puede contactar al servicio de monitoreo, continuar igual
                        Console.WriteLine($"⚠️ No se pudo verificar estado del microservicio: {ex.Message}");
                    }
                }

                // 2. PROCESAMIENTO NORMAL DE IMÁGENES
                var base64Data = request.ImageBase64;
                var commaIndex = base64Data.IndexOf(',');
                if (commaIndex >= 0)
                    base64Data = base64Data.Substring(commaIndex + 1);

                byte[] imageBytes = Convert.FromBase64String(base64Data);

                string pathServidor = Path.Combine(ParameterDev.RutaFotosPersonal, request.PrsDocumentNumber + ".jpg");

                if (!File.Exists(pathServidor))
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontro imagen de esta persona en el servidor");
                }

                byte[] imageBytesServidor = File.ReadAllBytes(pathServidor);

                // 3. ENVIAR AL MICROSERVICIO
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30); // Timeout de 30 segundos

                    using (var form = new MultipartFormDataContent())
                    {
                        form.Add(new ByteArrayContent(imageBytes), "image1", "captura.jpg");
                        form.Add(new ByteArrayContent(imageBytesServidor), "image2", "registro.jpg");
                        form.Add(new StringContent(request.PrsDocumentNumber), "dni");

                        try
                        {
                            var response = await client.PostAsync(ROOT_API_PYTHON+ "/compare_faces", form);
                            var resultContent = await response.Content.ReadAsStringAsync();

                            // Retornar la respuesta original del microservicio
                            return new HttpResponseMessage(response.StatusCode)
                            {
                                Content = new StringContent(resultContent, Encoding.UTF8, "application/json")
                            };
                        }
                        catch (TaskCanceledException)
                        {
                            return Request.CreateResponse(HttpStatusCode.RequestTimeout,
                                new
                                {
                                    success = false,
                                    message = "Tiempo de espera agotado con el servicio de reconocimiento facial"
                                });
                        }
                        catch (Exception ex)
                        {
                            return Request.CreateResponse(HttpStatusCode.InternalServerError,
                                new
                                {
                                    success = false,
                                    message = $"Error en el servicio de reconocimiento facial: {ex.Message}"
                                });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError,
                    new
                    {
                        success = false,
                        message = $"Error interno: {ex.Message}"
                    });
            }
        }

        // DTO
        public class PhotoRequest
        {
            public string PrsDocumentNumber { get; set; }
            public string ImageBase64 { get; set; }
        }

        [HttpGet]
        [Route("photoFignature")]
        public HttpResponseMessage GetPhotoFignature(string DocumentNumber, int requestID)
        {
            FileStream fs;
            string pathPhoto = "";

            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string white = Path.Combine(basePath, "Images", "Firmas", "white.jpg");
            //pathPhoto = ParameterDev.RutaFotosFirmas + DocumentNumber + ".jpg";
            pathPhoto = Path.Combine(basePath, "Images", "Firmas", DocumentNumber + ".jpg");

            if (File.Exists(pathPhoto))
                fs = new FileStream(pathPhoto, FileMode.Open);
            else
                fs = new FileStream(white, FileMode.Open);
            /*if (File.Exists(pathPhoto))
                fs = new FileStream(pathPhoto, FileMode.Open);
            else
                //fs = new FileStream("D:\\Luis Ancajima\\FotosFirmas\\" + "User.png", FileMode.Open);
                fs = new FileStream("D:\\lancajima\\SunExpert.Api.Sunshine\\Images\\" + "User.png", FileMode.Open);*/

            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(fs)
            };

            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("image/jpg");

            return resp;
        }

        [HttpPost]
        [Route("uploadFile")]
        public IHttpActionResult uploadFile()
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;

                if (httpRequest.Files.Count > 0)
                {
                    var docfiles = new List<string>();

                    var postedFile = httpRequest.Files[0];
                    var filePath = HttpContext.Current.Server.MapPath("~/Hubs/" + postedFile.FileName);
                    postedFile.SaveAs(filePath);

                    return Ok(filePath);
                }
                else return BadRequest("No cargo ningún archivo");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpGet]
        [Route("MealPhoto")]
        [AllowAnonymous]
        public HttpResponseMessage GetDinngHallPhoto(byte TypeMeal)
        {
            FileStream fs;
            string pathPhoto;

            pathPhoto = ConfigurationManager.AppSettings["PATH_IMAGES"] + "dinninghall/" + TypeMeal.ToString() + ".jpg";
            if (File.Exists(pathPhoto))
                fs = new FileStream(pathPhoto, FileMode.Open);
            else
                fs = new FileStream(ConfigurationManager.AppSettings["PATH_IMAGES"] + "User.png", FileMode.Open);

            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(fs)
            };

            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("image/jpg");

            return resp;
        }

        //Subida de archivos generico 
        [HttpPost]
        [Route("uploadfiles")]
        public IHttpActionResult UploadFileDocument(string PrsDocumentNumber, int requestID, int parameter)
        {
                try
                {
                    var httpRequest = HttpContext.Current.Request;
                    var ruta = "";
                    if (httpRequest.Files.Count > 0)
                    {
                        var docfiles = new List<string>();
                        foreach (string files in httpRequest.Files)
                        {
                            var fileContent = httpRequest.Files[files];
                            if (fileContent != null && fileContent.ContentLength > 0)
                            {
                                using (Stream st = fileContent.InputStream)
                                //evaluar que tipo es para la ruta
                                // 1 ---- amonestaciones
                                // 2 ---- asignaciones
                                // 3 ---- AnexosSap
                                // 4 ---- Vacunas
                                // 5 ---- Certificaciones
                                // 6 ---- BK Embarque
                                // 11 ---- Anexos para pago transportista
                                {


                                    switch (parameter)
                                    {
                                        case 1:
                                            ruta = ParameterDev.RutaAmonestaciones;
                                            break;

                                        case 2:
                                            ruta = ParameterDev.RutaAsignacionFamiliar;
                                            break;

                                        case 3:
                                            ruta = ParameterDev.RutaAnexosSAP;
                                            break;
                                        case 4:
                                            ruta = ParameterDev.RutaVacunas;
                                            break;
                                        case 5:
                                            ruta = ParameterDev.RutaCertificacionLote;
                                            break;
                                        case 6:
                                            ruta = ParameterDev.RutaEmbarqueBK;
                                            break;
                                        case 7:
                                            ruta = ParameterDev.RutaEmbarqueBL;
                                            break;
                                        case 8:
                                            ruta = ParameterDev.RutaEmbarqueDAM;
                                            break;
                                        case 9:
                                            ruta = ParameterDev.RutaCartaCompromisoConductor;
                                            break;
                                        case 10:
                                            ruta = ParameterDev.RutaArchivoFotoMuestreoCongelado;
                                            break;
                                        case 11:
                                            ruta = ParameterDev.RutaAnexosPagoTransportista;
                                            break;
                                        case 12:
                                            ruta = ParameterDev.RutaFotosPersonal;
                                            break;
                                        default:
                                            ruta = null;
                                            break;
                                    }

                                    if (ruta == null)
                                    {
                                        return BadRequest("Ruta no encontrada");
                                    }

                                    var path = Path.Combine(ruta, PrsDocumentNumber);

                                    if (parameter != 3 && parameter != 4 && parameter != 10 && parameter != 12)
                                    {
                                        if (PrsDocumentNumber != null)
                                        {
                                            using (ZipFile fileZip = new ZipFile(path + ".zip"))
                                            {
                                                fileZip.AddEntry(fileContent.FileName, st);
                                                fileZip.Save();
                                            }
                                        }
                                        else
                                        {
                                            var path1 = Path.Combine(ruta, PrsDocumentNumber);
                                            using (ZipFile fileZip = new ZipFile(path1 + ".zip"))
                                            {
                                                fileZip.AddEntry(fileContent.FileName, st);
                                                fileZip.Save();
                                            }
                                        }
                                    }
                                    else
                                    {

                                        var path2 = parameter != 12 ? Path.Combine(ruta, fileContent.FileName) : Path.Combine(ruta, PrsDocumentNumber + ".jpg");

                                        if (!Directory.Exists(path2))
                                        {
                                            fileContent.SaveAs(path2);
                                        }
                                        //else return BadRequest("ruta no encontrada");
                                    }

                                    //ruta = parameter == 1 ? ParameterDev.RutaAmonestaciones : (parameter == 2 ? ParameterDev.RutaAsignacionFamiliar : parameter ==3 ? ParameterDev.RutaAnexosSAP: parameter == 4 ? ParameterDev.RutaVacunas : null);
                                    //if(parameter != 4)
                                    //{
                                    //    if (PrsDocumentNumber != null)
                                    //    {

                                    //        using (ZipFile fileZip = new ZipFile(path + ".zip"))
                                    //        {
                                    //            fileZip.AddEntry(fileContent.FileName, st);
                                    //            fileZip.Save();
                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        var path1 = Path.Combine(ruta, PrsDocumentNumber);
                                    //        using (ZipFile fileZip = new ZipFile(path1 + ".zip"))
                                    //        {
                                    //            fileZip.AddEntry(fileContent.FileName, st);
                                    //            fileZip.Save();
                                    //        }
                                    //    }
                                    //}
                                    //var path2 = Path.Combine(ruta, fileContent.FileName);

                                    //if (!Directory.Exists(path2))
                                    //{
                                    //    fileContent.SaveAs(path2);
                                    //}
                                    //else return Ok("ruta no encontrada");

                                    //using (File falile= new File(path2 + ".txt"))
                                    //{
                                    //    zzzz
                                    //    ziofile.AddEntry(fileContent.FileName, st);
                                    //    ziofile.Save();
                                    //}
                                }
                            }
                        }
                        //Se asegregó
                        var postedFile = httpRequest.Files[0];
                        var filePath = HttpContext.Current.Server.MapPath(ruta + PrsDocumentNumber + postedFile.FileName);
                        //postedFile.SaveAs(filePath);--

                        return Ok(filePath);
                    }
                    else return BadRequest("No cargo ningún archivo");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        //Subida de archivos generico 
        [HttpPost]
        [Route("uploadfilesgeneric")]
        public IHttpActionResult UploadFileDocumentGeneric(string DocumentName, int requestID, string parameterName, int isZip)
        {
            try
            {
                if (requestID == 0)
                {
                    return BadRequest("No existe el usuario");
                }

                var httpRequest = HttpContext.Current.Request;
                var ruta = "";
                if (httpRequest.Files.Count > 0)
                {
                    var docfiles = new List<string>();
                    foreach (string files in httpRequest.Files)
                    {
                        var fileContent = httpRequest.Files[files];
                        if (fileContent != null && fileContent.ContentLength > 0)
                        {
                            using (Stream st = fileContent.InputStream)
                            {
                                GenParameterCE prm = new GenParameterCE();
                                prm = _generalService.GenParameter_Search(new GenParameterFilter { PrmName = parameterName });

                                if (prm.PrmValue != "")
                                {
                                    ruta = prm.PrmValue;
                                }


                                if (ruta == null)
                                {
                                    return BadRequest("Ruta no encontrada");
                                }

                                var path = Path.Combine(ruta, DocumentName);

                                if (isZip == 1)
                                {
                                    if (DocumentName != null)
                                    {
                                        using (ZipFile fileZip = new ZipFile(path + ".zip"))
                                        {
                                            fileZip.AddEntry(fileContent.FileName, st);
                                            fileZip.Save();
                                        }
                                    }
                                    else
                                    {
                                        var path1 = Path.Combine(ruta, DocumentName);
                                        using (ZipFile fileZip = new ZipFile(path1 + ".zip"))
                                        {
                                            fileZip.AddEntry(fileContent.FileName, st);
                                            fileZip.Save();
                                        }
                                    }
                                }
                                else
                                {
                                    var path2 = Path.Combine(ruta, fileContent.FileName);

                                    if (!Directory.Exists(path2))
                                    {
                                        fileContent.SaveAs(path2);
                                    }
                                    else return BadRequest("ruta no encontrada");
                                }

                            }
                        }
                    }
                    //Se asegregó
                    var postedFile = httpRequest.Files[0];
                    var filePath = HttpContext.Current.Server.MapPath(ruta + DocumentName + postedFile.FileName);
                    //postedFile.SaveAs(filePath);--

                    return Ok(filePath);
                }
                else return BadRequest("No cargo ningún archivo");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }


        [HttpGet]
        [Route("dowloadfiles")]
        public HttpResponseMessage GetHelperDocument(string PrsDocumentNumber, int requestID, string filename, int parameter)
        {
            FileStream fs;
            string filePath;
            MemoryStream st = null;

            if (PrsDocumentNumber != null && PrsDocumentNumber.Length > 0 && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    //filePath = parameter == 1 ? ParameterDev.RutaAmonestaciones : (parameter == 2 ? ParameterDev.RutaAsignacionFamiliar : null);
                    switch (parameter)
                    {
                        case 1:
                            filePath = ParameterDev.RutaAmonestaciones;
                            break;

                        case 2:
                            filePath = ParameterDev.RutaAsignacionFamiliar;
                            break;

                        case 3:
                            filePath = ParameterDev.RutaAnexosSAP;
                            break;
                        case 4:
                            filePath = ParameterDev.RutaVacunas;
                            break;
                        case 5:
                            filePath = ParameterDev.RutaCertificacionLote;
                            break;
                        case 6:
                            filePath = ParameterDev.RutaEmbarqueBK;
                            break;
                        case 7:
                            filePath = ParameterDev.RutaEmbarqueBL;
                            break;
                        case 8:
                            filePath = ParameterDev.RutaEmbarqueDAM;
                            break;
                        case 9:
                            filePath = ParameterDev.RutaCartaCompromisoConductor;
                            break;
                        case 11:
                            filePath = ParameterDev.RutaAnexosPagoTransportista;
                            break;
                        default:
                            filePath = null;
                            break;
                    }

                    var path = Path.Combine(filePath, PrsDocumentNumber + ".zip");
                    if (File.Exists(path))
                    {
                        using (ZipFile zipFile = ZipFile.Read(path))
                        {
                            foreach (ZipEntry entry in zipFile.Entries)
                            {
                                //  if (!entry.FileName.EndsWith(".pdf"))
                                //    continue;

                                var file = Path.GetFileName(entry.FileName);
                                if (file == filename)
                                {
                                    st = new MemoryStream();
                                    entry.Extract(st);
                                    st.Seek(0, SeekOrigin.Begin);

                                    break;
                                }
                            }
                        }

                    }
                }
            }
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(st)
            };

            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

            return resp;
        }
        [HttpPost]
        [Route("deletefile")]
        public IHttpActionResult RemoveFile(string PrsDocumentNumber, int requestID, int parameter, string fileName)
        {
            try
            {
                var filePath = parameter == 1 ? ParameterDev.RutaAmonestaciones : (parameter == 2 ? ParameterDev.RutaAsignacionFamiliar : null);
                var path = Path.Combine(filePath, PrsDocumentNumber + ".zip");
                if (!System.IO.File.Exists(path))
                {
                    throw new FileNotFoundException("Zipfile " + Path.Combine(filePath, PrsDocumentNumber + ".zip") + " no existe!!!");
                }
                else
                {
                    using (var zip = new ZipFile(Path.Combine(filePath, PrsDocumentNumber + ".zip")))
                    {
                        foreach (ZipEntry entry in zip.Entries)
                        {
                            var file = entry.FileName;
                            if (file == fileName)
                            {
                                if (zip.Entries.Count >= 1)
                                {
                                    zip.RemoveEntry(fileName);
                                    zip.Save();
                                }
                                else
                                {
                                    zip.RemoveEntry(fileName + ".pdf");
                                    zip.Save();
                                    if (zip.Entries.Count == 0)
                                        System.IO.File.Delete(Path.Combine(filePath, PrsDocumentNumber + ".zip"));

                                }
                                return Json(fileName + ".Eliminado");
                            }
                        }
                        return Json("No cuentan con archivos");
                    }
                }
            }
            catch (Exception e)
            {
                return BadRequest("No se puedo eliminar" + e.GetBaseException().Message);
            }
        }
    }
}
