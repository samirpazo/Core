using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using SunExpert.General.ServiceInterface;
using SunExpert.General.Domain;
using System.Linq;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Web;
using System.Security.Claims;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/GenUploadFiles")]
    [Authorize]
    public class GenUploadFilesController : BaseApiController
    {
        private readonly IGeneralService _generalService;

        public GenUploadFilesController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("upload")]
        public async Task<IHttpActionResult> Upload()
        {
            if (!Request.Content.IsMimeMultipartContent())
            {
                return StatusCode(HttpStatusCode.UnsupportedMediaType);
            }

            try
            {
                var provider = new MultipartFormDataStreamProvider(Path.GetTempPath());
                await Request.Content.ReadAsMultipartAsync(provider);

                if (!provider.FileData.Any())
                {
                    return BadRequest("No se ha subido ningún archivo.");
                }

                var file = provider.FileData[0];
                var fileName = provider.FormData["nameFile"];
                var filePath = provider.FormData["genParameter"];
                var overwrite = provider.FormData["overwrite"]?.ToLower() == "true";

                if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(filePath))
                {
                    return BadRequest("Parámetros inválidos.");
                }

                var originalFileName = file.Headers.ContentDisposition.FileName?.Trim('"');
                if (string.IsNullOrEmpty(originalFileName))
                {
                    return BadRequest("Nombre de archivo inválido.");
                }

                string fileExtension = Path.GetExtension(originalFileName);
                var newFileName = fileName + fileExtension;

                var filter = new GenParameterFilter { PrmName = filePath };
                GenParameterCE respList = _generalService.GenParameter_Search(filter);

                if (respList == null)
                {
                    return BadRequest("No se encontró la ruta en la base de datos.");
                }

                var newFilePath = respList.PrmValue;

                if (string.IsNullOrEmpty(newFilePath) || !Directory.Exists(newFilePath))
                {
                    return BadRequest("La ruta especificada no existe.");
                }

                var fullPath = Path.Combine(newFilePath, newFileName);

                if (File.Exists(fullPath))
                {
                    if (!overwrite)
                    {
                        return Content(HttpStatusCode.Conflict, new { message = "El archivo ya existe.", needsConfirmation = true });
                    }
                    File.Delete(fullPath);
                }

                File.Move(file.LocalFileName, fullPath);

                return Ok(new { message = "Archivo subido correctamente.", path = fullPath, fileName = newFileName });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getFile")]
        [Authorize]
        public IHttpActionResult GetFile([FromUri] string genParameter, [FromUri] string nameFile, [FromUri] bool isImg = false)
        {
            try
            {
                if (string.IsNullOrEmpty(genParameter) || string.IsNullOrEmpty(nameFile))
                {
                    return BadRequest("Parámetros inválidos.");
                }

                string filePath = ResolveBasePath(genParameter);

                if (string.IsNullOrEmpty(filePath) || !Directory.Exists(filePath))
                {
                    return BadRequest("La ruta especificada no existe.");
                }

                var files = Directory.GetFiles(filePath, nameFile + ".*");

                if (!files.Any())
                {
                    if (genParameter == "Ruta_Imagenes_RH")
                    {
                        files = Directory.GetFiles(filePath, "User.png");
                    }
                    else
                    {
                        return NotFound();
                    }
                }

                var fileToReturn = files.First();
                var fileBytes = File.ReadAllBytes(fileToReturn);
                var contentType = MimeMapping.GetMimeMapping(fileToReturn);

                if (isImg && contentType.StartsWith("image/"))
                {
                    var base64String = Convert.ToBase64String(fileBytes);
                    return Ok(new { base64 = $"data:{contentType};base64,{base64String}" });
                }

                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(fileBytes)
                    {
                        Headers = { ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType) }
                    }
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // Vista previa: prepara el archivo (Office -> PDF) para ser mostrado en el navegador
        [HttpGet]
        [Route("preview")]
        public IHttpActionResult Preview([FromUri] string genParameter, [FromUri] string nameFile)
        {
            try
            {
                if (string.IsNullOrEmpty(genParameter) || string.IsNullOrEmpty(nameFile))
                {
                    return BadRequest("Parámetros inválidos.");
                }

                string filePath = ResolveBasePath(genParameter);

                if (string.IsNullOrEmpty(filePath) || !Directory.Exists(filePath))
                {
                    return BadRequest("La ruta especificada no existe.");
                }

                var files = Directory.GetFiles(filePath, nameFile + ".*");

                if (!files.Any())
                {
                    return NotFound();
                }

                var fileToReturn = files.First();
                var ext = Path.GetExtension(fileToReturn).ToLowerInvariant();

                // Imágenes y PDF se devuelven tal cual
                if (IsImage(ext) || ext == ".pdf")
                {
                    var bytes = File.ReadAllBytes(fileToReturn);
                    var contentType = MimeMapping.GetMimeMapping(fileToReturn);
                    return ResponseMessage(new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new ByteArrayContent(bytes)
                        {
                            Headers = { ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType) }
                        }
                    });
                }

                // Office u otros formatos convertibles -> PDF
                if (IsConvertibleOffice(ext))
                {
                    // Deja que tú implementes OfficePreviewService donde corresponda
                    //byte[] pdfBytes = null;

                    // Ejemplo de uso esperado (descomentar cuando tengas la clase):
                     //pdfBytes = _officePreviewService.ConvertToPdf(fileToReturn);
                     var pdfBytes = _generalService.ConvertToPdf(fileToReturn);

                    if (pdfBytes != null)
                    {
                        return ResponseMessage(new HttpResponseMessage(HttpStatusCode.OK)
                        {
                            Content = new ByteArrayContent(pdfBytes)
                            {
                                Headers = { ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf") }
                            }
                        });
                    }
                }

                // Fallback: devolver binario original para descarga/botón "Descargar"
                var originalBytes = File.ReadAllBytes(fileToReturn);
                var originalContentType = MimeMapping.GetMimeMapping(fileToReturn);
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(originalBytes)
                    {
                        Headers = { ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(originalContentType) }
                    }
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getCountFiles")]
        public IHttpActionResult GetFiles([FromUri] string genParameter)
        {
            try
            {
                if (string.IsNullOrEmpty(genParameter))
                {
                    return BadRequest("Parámetro inválido.");
                }

                var filter = new GenParameterFilter { PrmName = genParameter };
                GenParameterCE respList = _generalService.GenParameter_Search(filter);

                if (respList == null)
                {
                    return BadRequest("No se encontró la ruta en la base de datos.");
                }

                var filePath = respList.PrmValue;

                if (string.IsNullOrEmpty(filePath) || !Directory.Exists(filePath))
                {
                    return BadRequest("La ruta especificada no existe.");
                }

                var files = Directory.GetFiles(filePath).Select(Path.GetFileName).ToList();

                return Ok(files);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("getPaymentSlips")]
        public IHttpActionResult GetPaymentSlips(string PrsDocumentNumber, string genParameter, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                if (string.IsNullOrEmpty(genParameter))
                    return BadRequest("Parámetro inválido.");

                var filter = new GenParameterFilter { PrmName = genParameter };
                GenParameterCE respList = _generalService.GenParameter_Search(filter);

                if (respList == null)
                    return BadRequest("No se encontró la ruta en la base de datos.");

                var filePath = respList.PrmValue;

                if (!Directory.Exists(filePath))
                    return BadRequest("La ruta configurada no existe en el servidor.");

                var result = GetPdfYearMonthWeekStructure(filePath, PrsDocumentNumber);

                if (!result.Any())
                    return Ok(new { message = "No se encontraron boletas para este documento." });

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        private List<object> GetPdfYearMonthWeekStructure(string rootPath, string dni)
        {
            var yearsList = new List<object>();

            foreach (var yearDir in Directory.GetDirectories(rootPath))
            {
                string yearName = Path.GetFileName(yearDir);
                if (!int.TryParse(yearName, out _)) continue; // Saltar si no es un año

                var monthsList = new List<object>();

                foreach (var monthDir in Directory.GetDirectories(yearDir))
                {
                    string monthName = Path.GetFileName(monthDir);

                    // PDFs directamente en el mes (planilla mensual)
                    var monthFiles = Directory.GetFiles(monthDir, "*.pdf")
                                              .Where(f => Path.GetFileName(f).StartsWith(dni))
                                              .Select(Path.GetFileName)
                                              .ToList();

                    // Subcarpetas de semanas (planilla semanal)
                    var weeksList = new List<object>();
                    foreach (var weekDir in Directory.GetDirectories(monthDir))
                    {
                        string weekName = Path.GetFileName(weekDir);

                        var weekFiles = Directory.GetFiles(weekDir, "*.pdf")
                                                 .Where(f => Path.GetFileName(f).StartsWith(dni))
                                                 .Select(Path.GetFileName)
                                                 .ToList();

                        if (weekFiles.Any())
                        {
                            weeksList.Add(new
                            {
                                name = weekName,
                                files = weekFiles
                            });
                        }
                    }

                    if (monthFiles.Any() || weeksList.Any())
                    {
                        monthsList.Add(new
                        {
                            name = monthName,
                            files = monthFiles,
                            weeks = weeksList
                        });
                    }
                }

                if (monthsList.Any())
                {
                    yearsList.Add(new
                    {
                        year = int.Parse(yearName),
                        months = monthsList
                    });
                }
            }

            return yearsList;
        }

        #region Helpers preview/paths

        private string ResolveBasePath(string genParameter)
        {
            if (string.IsNullOrEmpty(genParameter)) return null;

            // Si viene una ruta física completa, se usa tal cual
            if (genParameter.Contains("/") || genParameter.Contains("\\"))
            {
                return genParameter;
            }

            var filter = new GenParameterFilter { PrmName = genParameter };
            GenParameterCE respList = _generalService.GenParameter_Search(filter);

            if (respList == null)
            {
                return null;
            }

            return respList.PrmValue;
        }

        private static bool IsImage(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            ext = ext.ToLowerInvariant();
            string[] imgExt = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            return imgExt.Contains(ext);
        }

        private static bool IsWord(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            ext = ext.ToLowerInvariant();
            string[] list = { ".doc", ".docx", ".rtf" };
            return list.Contains(ext);
        }

        private static bool IsExcel(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            ext = ext.ToLowerInvariant();
            string[] list = { ".xls", ".xlsx" };
            return list.Contains(ext);
        }

        private static bool IsPowerPoint(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            ext = ext.ToLowerInvariant();
            string[] list = { ".ppt", ".pptx" };
            return list.Contains(ext);
        }

        private static bool IsConvertibleOffice(string ext)
        {
            return IsWord(ext) || IsExcel(ext) || IsPowerPoint(ext);
        }

        #endregion
    }
}
