using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Microsoft.AspNet.SignalR.Client;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.Service;
using System.Configuration;
using SunExpert.Helper.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/SignatureCircuit")]
    public class SignatureCircuitController : BaseApiController
    {
        private readonly SecurityService _securityService;
        private readonly IGeneralService _generalService;

        public SignatureCircuitController(IGenParameterSystemService parameterService, IGeneralService generalService) 
            : base(parameterService)
        {
            _securityService = new SecurityService();
            _generalService = generalService;
        }

        [HttpPost]
        [Route("create")]
        public async Task<IHttpActionResult> Create(int requestID)
        {
            if (!Request.Content.IsMimeMultipartContent())
                return StatusCode(HttpStatusCode.UnsupportedMediaType);

            try
            {
                var provider = new MultipartFormDataStreamProvider(Path.GetTempPath());
                await Request.Content.ReadAsMultipartAsync(provider);

                // Leer datos del formulario
                var circuitName = provider.FormData["circuitName"];
                var signersJson = provider.FormData["signers"]; // JSON array de IDs de usuario ordenados
                
                if (string.IsNullOrEmpty(circuitName) || string.IsNullOrEmpty(signersJson))
                    return BadRequest("Datos incompletos.");

                var signersList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<int?>>(signersJson);
                if (signersList == null || !signersList.Any())
                    return BadRequest("Debe seleccionar al menos un firmante.");

                if (signersList.Any(s => s == null || s == 0))
                    return BadRequest("Uno o más firmantes no tienen un ID de usuario válido.");

                // 1. Generar Código Único para la Carpeta
                string uniqueCode = Guid.NewGuid().ToString();
                
                // Obtener ruta base desde parámetros (ej. Ruta_Circuitos_Firma)
                var filter = new GenParameterFilter { PrmName = "Ruta_Circuitos_Firma" };
                GenParameterCE prm = _generalService.GenParameter_Search(filter);
                string basePath = prm?.PrmValue;

                if (string.IsNullOrEmpty(basePath) || !Directory.Exists(basePath))
                    return BadRequest("Ruta base de circuitos no configurada o no existe.");

                string circuitPath = Path.Combine(basePath, uniqueCode);
                Directory.CreateDirectory(circuitPath);

                // 2. Guardar Archivos
                var documents = new List<SecSignatureCircuitDocumentCE>();
                foreach (var file in provider.FileData)
                {
                    var originalName = file.Headers.ContentDisposition.FileName.Trim('"');
                    var destPath = Path.Combine(circuitPath, originalName);
                    
                    if (File.Exists(destPath)) File.Delete(destPath);
                    File.Move(file.LocalFileName, destPath);

                    documents.Add(new SecSignatureCircuitDocumentCE { ScdOriginalName = originalName });
                }

                // 3. Crear Estructura de Datos
                var circuitCE = new SecSignatureCircuitCE
                {
                    SciName = circuitName,
                    SciCode = uniqueCode,
                    Signers = signersList.Select((uid, index) => new SecSignatureCircuitSignerCE 
                    { 
                        UsrID = uid.Value, 
                        ScsOrder = index + 1 
                    }).ToList(),
                    Documents = documents
                };

                int usrCreate = requestID; // Usar el requestID recibido
                var createdCircuit = _securityService.SecSignatureCircuit_Insert(circuitCE, usrCreate);

                // 4. Notificar al Primer Firmante
                if (circuitCE.Signers.Any())
                {
                    var firstSigner = circuitCE.Signers.First();
                    NotifySigner(firstSigner.UsrID, createdCircuit.SciID, circuitName);
                }

                return Ok(new { success = true, circuitId = createdCircuit.SciID, code = uniqueCode });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("get/{id}")]
        public IHttpActionResult Get(int id)
        {
            try
            {
                var circuit = _securityService.SecSignatureCircuit_GetByID(id);
                if (circuit == null) return NotFound();
                return Ok(circuit);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("pending")]
        public IHttpActionResult ListPending(int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);
                // Validar requestID si es necesario, o usar usrCurrent
                if (requestID > 0 && requestID != usrCurrent) return BadRequest("Credenciales inválidas");

                var list = _securityService.SecSignatureCircuit_ListPending(usrCurrent);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("sign")]
        public async Task<IHttpActionResult> Sign(int requestID)
        {
            if (!Request.Content.IsMimeMultipartContent())
                return StatusCode(HttpStatusCode.UnsupportedMediaType);

            try
            {
                var provider = new MultipartFormDataStreamProvider(Path.GetTempPath());
                await Request.Content.ReadAsMultipartAsync(provider);

                var sciIDStr = provider.FormData["sciID"];
                if (string.IsNullOrEmpty(sciIDStr)) return BadRequest("Falta ID del circuito");
                int sciID = int.Parse(sciIDStr);

                int usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (requestID > 0 && requestID != usrCurrent) return BadRequest("Credenciales inválidas");

                // Obtener info del circuito para saber la ruta
                var circuit = _securityService.SecSignatureCircuit_GetByID(sciID);
                if (circuit == null) return NotFound();

                var filter = new GenParameterFilter { PrmName = "Ruta_Circuitos_Firma" };
                GenParameterCE prm = _generalService.GenParameter_Search(filter);
                string basePath = prm?.PrmValue;
                string circuitPath = Path.Combine(basePath, circuit.SciCode);

                var signedDocs = new List<SecSignatureCircuitDocumentCE>();

                // Procesar archivos firmados subidos
                foreach (var file in provider.FileData)
                {
                    // El nombre del campo del archivo debe contener el ID del documento: "file_123"
                    var fieldName = file.Headers.ContentDisposition.Name.Trim('"');
                    if (fieldName.StartsWith("file_"))
                    {
                        int docID = int.Parse(fieldName.Substring(5));
                        var originalFileName = file.Headers.ContentDisposition.FileName.Trim('"');
                        
                        // Generar nuevo nombre con versión (ej. doc_v2.pdf)
                        // O simplemente usar el nombre que viene si el frontend ya lo gestionó, 
                        // pero mejor controlarlo aquí.
                        // Estrategia: docOriginal_PasoX.pdf
                        
                        string ext = Path.GetExtension(originalFileName);
                        string nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
                        
                        // Si el nombre ya tiene _vX, lo limpiamos o simplemente agregamos el nuevo sufijo
                        // Para simplificar, usamos el nombre original del documento en BD y le pegamos el paso actual
                        var docBD = circuit.Documents.FirstOrDefault(d => d.ScdID == docID);
                        if (docBD != null)
                        {
                            string baseName = Path.GetFileNameWithoutExtension(docBD.ScdOriginalName);
                            string newName = $"{baseName}_v{circuit.SciCurrentStep}{ext}";
                            string destPath = Path.Combine(circuitPath, newName);

                            if (File.Exists(destPath)) File.Delete(destPath);
                            File.Move(file.LocalFileName, destPath);

                            signedDocs.Add(new SecSignatureCircuitDocumentCE 
                            { 
                                ScdID = docID, 
                                ScdCurrentName = newName 
                            });
                        }
                    }
                }

                // Actualizar BD y avanzar paso
                _securityService.SecSignatureCircuit_SignStep(sciID, usrCurrent, signedDocs);

                // Notificar al siguiente (si existe)
                var updatedCircuit = _securityService.SecSignatureCircuit_GetByID(sciID);
                if (updatedCircuit.SciStatus == 2) // En proceso
                {
                    var nextSigner = updatedCircuit.Signers.FirstOrDefault(s => s.ScsOrder == updatedCircuit.SciCurrentStep);
                    if (nextSigner != null)
                    {
                        NotifySigner(nextSigner.UsrID, sciID, updatedCircuit.SciName);
                    }
                }
                else if (updatedCircuit.SciStatus == 3) // Completado
                {
                    // Notificar al creador
                    NotifySigner(updatedCircuit.UsrCreateID, sciID, updatedCircuit.SciName + " (Completado)");
                }

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        private void NotifySigner(int userId, int circuitId, string circuitName)
        {
            try
            {
                var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                var hub = connection.CreateHubProxy("notification");
                connection.Start().Wait();
                
                // Enviar notificación al grupo/usuario específico
                // Asumimos que el ID de usuario se usa como grupo o identificador en SignalR
                hub.Invoke("SendMessageUser", 
                    $"Tiene documentos pendientes de firma en el circuito: {circuitName}", 
                    userId.ToString());
            }
            catch (Exception ex)
            {
                // Log error pero no detener flujo
                Console.WriteLine("Error enviando notificación: " + ex.Message);
            }
        }
    }
}
