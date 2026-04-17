using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Request;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnCandidateProcess")]
    public class HmnCandidateProcessController : BaseApiController
    {

        IHumanResourceService _service;

        public HmnCandidateProcessController(IHumanResourceService service)
        {
            _service = service;
        }

        #region Register Candidate
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnCandidateProcess_I([FromBody] HmnCandidateProcess obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        obj.CurrentStageID = 2; // FilterRH stage
                        obj = _service.HmnCandidateProcess_I(obj);
                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Update Candidate Status
        [HttpPost]
        [Route("updateStatus")]
        public IHttpActionResult HmnCandidateProcess_UpdateStatus(int CprID, int CprStatus, string Observation, int requestID)
        {
            try
            {
                if (CprID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        int result = _service.HmnCandidateProcess_UpdateStatus(CprID, CprStatus, Observation, requestID);
                        return Ok(new { rowsAffected = result });
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Advance Candidate to Next Stage
        [HttpPost]
        [Route("advanceStage")]
        public IHttpActionResult HmnCandidateProcess_AdvanceStage(int CprID, int NextStageID, string Observation, int requestID)
        {
            try
            {
                if (CprID > 0 && NextStageID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        int result = _service.HmnCandidateProcess_AdvanceStage(CprID, NextStageID, Observation, requestID);
                        return Ok(new { rowsAffected = result });
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Get Stage History
        [HttpPost]
        [Route("stageHistory")]
        public IHttpActionResult HmnCandidateStageHistory_ByCprID(int CprID, int requestID)
        {
            try
            {
                if (CprID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnCandidateStageHistory_ByCprID(CprID);
                        return Ok(result);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Save Interview Responses
        [HttpPost]
        [Route("saveInterviewResponses")]
        public IHttpActionResult HmnCandidateInterviewResponse_Save(int CprID, string ResponsesJSON, int requestID)
        {
            try
            {
                if (CprID > 0 && !string.IsNullOrEmpty(ResponsesJSON) && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        int result = _service.HmnCandidateInterviewResponse_Save(CprID, ResponsesJSON, requestID);
                        return Ok(new { rowsAffected = result });
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Get Interview Responses
        [HttpPost]
        [Route("getInterviewResponses")]
        public IHttpActionResult HmnCandidateInterviewResponse_ByCprID(int CprID, int requestID)
        {
            try
            {
                if (CprID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnCandidateInterviewResponse_ByCprID(CprID);
                        return Ok(result);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Get Boss Interview Approval List
        [HttpPost]
        [Route("bossApprovalList")]
        public IHttpActionResult HmnCandidateProcess_BossApprovalList(int PstResponsibleID, bool IsAdmin, int requestID)
        {
            try
            {
                
                if (((IsAdmin == true) || PstResponsibleID > 0) && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnCandidateProcess_BossApprovalListByResponsible(PstResponsibleID, IsAdmin);
                        return Ok(result);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Set Start Date
        [HttpPost]
        [Route("setStartDate")]
        public IHttpActionResult HmnCandidateProcess_SetStartDate([FromBody] HmnCandidateWelcomeRequest request, int requestID)
        {
            try
            {
                if (request == null || request.CprID <= 0 || requestID <= 0)
                    return BadRequest("Datos inválidos");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                int result = _service.HmnCandidateProcess_SetStartDate(request.CprID, request.CprStartDate, requestID);

                return Ok(new
                {
                    success = result > 0,
                    rowsAffected = result,
                    CprID = request.CprID,
                    CprStartDate = request.CprStartDate
                });
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Get Welcome Data
        [HttpPost]
        [Route("welcomeData")]
        public IHttpActionResult HmnCandidateProcess_WelcomeData(int CprID, int requestID)
        {
            try
            {
                if (CprID <= 0 || requestID <= 0)
                    return BadRequest("Datos inválidos");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                var result = _service.HmnCandidateProcess_GetWelcomeData(CprID);
                if (result == null)
                    return BadRequest("No se encontró información de bienvenida para el candidato");

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Prepare Welcome Email
        [HttpPost]
        [Route("prepareWelcomeEmail")]
        public IHttpActionResult HmnCandidateProcess_PrepareWelcomeEmail([FromBody] HmnCandidateWelcomeRequest request, int requestID)
        {
            try
            {
                if (request == null || request.CprID <= 0 || requestID <= 0)
                    return BadRequest("Datos inválidos");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                _service.HmnCandidateProcess_SetStartDate(request.CprID, request.CprStartDate, requestID);

                var data = _service.HmnCandidateProcess_GetWelcomeData(request.CprID);
                if (data == null)
                    return BadRequest("No se encontró información de bienvenida para el candidato");

                var response = new HmnPrepareWelcomeEmailResponse
                {
                    CprID = data.CprID,
                    EmailTo = data.PemEmail,
                    Subject = "[SE] Bienvenido(a) a la familia Sunshine",
                    FullName = data.FullName,
                    PositionName = data.PositionName,
                    CprStartDate = data.CprStartDate,
                    StartDateText = data.CprStartDate.HasValue ? data.CprStartDate.Value.ToString("dd/MM/yyyy") : string.Empty,
                    CprSendNotification = data.CprSendNotification
                };

                return Ok(response);
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Prepare Rejection Email
        [HttpPost]
        [Route("prepareRejectionEmail")]
        public IHttpActionResult HmnCandidateProcess_PrepareRejectionEmail([FromBody] HmnCandidateWelcomeRequest request, int requestID)
        {
            try
            {
                if (request == null || request.CprID <= 0 || requestID <= 0)
                    return BadRequest("Datos inválidos");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                var data = _service.HmnCandidateProcess_GetWelcomeData(request.CprID);
                if (data == null)
                    return BadRequest("No se encontró información del candidato");

                var response = new HmnPrepareWelcomeEmailResponse
                {
                    CprID = data.CprID,
                    EmailTo = data.PemEmail,
                    Subject = "[SE] Comunicación de fin de proceso",
                    FullName = data.NtpName,
                    PositionName = data.PositionName,
                    CprStartDate = null,
                    StartDateText = string.Empty,
                    CprSendNotification = false
                };

                return Ok(response);
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Welcome Assets
        [HttpPost]
        [Route("welcomeAssets")]
        public IHttpActionResult HmnCandidateProcess_WelcomeAssets(int requestID)
        {
            try
            {
                if (requestID <= 0)
                    return BadRequest("Datos inválidos");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                var recruitmentFolder = HttpContext.Current.Server.MapPath("~/Templates/Recruitment");
                var templatePath = Path.Combine(recruitmentFolder, "WelcomeCandidateTemplate.html");

                if (!File.Exists(templatePath))
                    return BadRequest("No se encontró la plantilla de bienvenida");

                string templateHtml = File.ReadAllText(templatePath, Encoding.UTF8);

                var backgroundPath = Directory
                    .GetFiles(recruitmentFolder, "WelcomeBGTemplate*.*", SearchOption.TopDirectoryOnly)
                    .FirstOrDefault(path =>
                    {
                        var ext = Path.GetExtension(path)?.ToLowerInvariant();
                        return ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".webp";
                    });

                if (string.IsNullOrWhiteSpace(backgroundPath))
                {
                    backgroundPath = Directory
                        .GetFiles(recruitmentFolder, "*.*", SearchOption.TopDirectoryOnly)
                        .FirstOrDefault(path =>
                        {
                            var fileName = Path.GetFileName(path).ToLowerInvariant();
                            var ext = Path.GetExtension(path)?.ToLowerInvariant();
                            return (fileName.Contains("background") || fileName.Contains("bg"))
                                && (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".webp");
                        });
                }

                string backgroundImageDataUrl = null;
                if (!string.IsNullOrWhiteSpace(backgroundPath))
                {
                    var extension = Path.GetExtension(backgroundPath)?.Trim('.').ToLowerInvariant();
                    var mime = extension == "png" ? "image/png"
                        : extension == "jpg" || extension == "jpeg" ? "image/jpeg"
                        : extension == "webp" ? "image/webp"
                        : "application/octet-stream";
                    var base64 = Convert.ToBase64String(File.ReadAllBytes(backgroundPath));
                    backgroundImageDataUrl = $"data:{mime};base64,{base64}";
                }

                var templatesRootFolder = HttpContext.Current.Server.MapPath("~/Templates");
                var basePdfPaths = Directory.Exists(templatesRootFolder)
                    ? Directory.GetFiles(templatesRootFolder, "*.pdf", SearchOption.TopDirectoryOnly)
                    : new string[0];

                var extraPdfPaths = Directory.Exists(recruitmentFolder)
                    ? Directory.GetFiles(recruitmentFolder, "*.pdf", SearchOption.TopDirectoryOnly)
                    : new string[0];

                var pdfFiles = basePdfPaths
                    .Concat(extraPdfPaths)
                    .GroupBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
                    .Select(group => group.First())
                    .OrderBy(path => Path.GetFileName(path))
                    .Select(path => new HmnWelcomeAssetFileResponse
                    {
                        NameFile = Path.GetFileName(path),
                        AttachmentBytes = File.ReadAllBytes(path),
                        FileType = "pdf"
                    })
                    .ToList();

                var result = new HmnWelcomeAssetsResponse
                {
                    TemplateHtml = templateHtml,
                    Files = pdfFiles,
                    BackgroundImageDataUrl = backgroundImageDataUrl
                };

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Rejection Assets
        [HttpPost]
        [Route("rejectionAssets")]
        public IHttpActionResult HmnCandidateProcess_RejectionAssets(int requestID)
        {
            try
            {
                if (requestID <= 0)
                    return BadRequest("Datos inválidos");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                var recruitmentFolder = HttpContext.Current.Server.MapPath("~/Templates/Recruitment");
                var templatePath = Path.Combine(recruitmentFolder, "RejectionCandidateTemplate.html");

                if (!File.Exists(templatePath))
                    return BadRequest("No se encontró la plantilla de rechazo");

                string templateHtml = File.ReadAllText(templatePath, Encoding.UTF8);

                var backgroundPath = Directory
                    .GetFiles(recruitmentFolder, "*.*", SearchOption.TopDirectoryOnly)
                    .FirstOrDefault(path =>
                    {
                        var fileName = Path.GetFileName(path).ToLowerInvariant();
                        var ext = Path.GetExtension(path)?.ToLowerInvariant();
                        return (fileName.Contains("background") || fileName.Contains("bg"))
                            && (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".webp");
                    });

                string backgroundImageDataUrl = null;
                if (!string.IsNullOrWhiteSpace(backgroundPath))
                {
                    var extension = Path.GetExtension(backgroundPath)?.Trim('.').ToLowerInvariant();
                    var mime = extension == "png" ? "image/png"
                        : extension == "jpg" || extension == "jpeg" ? "image/jpeg"
                        : extension == "webp" ? "image/webp"
                        : "application/octet-stream";
                    var base64 = Convert.ToBase64String(File.ReadAllBytes(backgroundPath));
                    backgroundImageDataUrl = $"data:{mime};base64,{base64}";
                }

                var result = new HmnWelcomeAssetsResponse
                {
                    TemplateHtml = templateHtml,
                    Files = new List<HmnWelcomeAssetFileResponse>(),
                    BackgroundImageDataUrl = backgroundImageDataUrl
                };

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Set Notification Sent
        [HttpPost]
        [Route("setNotificationSent")]
        public IHttpActionResult HmnCandidateProcess_SetNotificationSent([FromBody] HmnCandidateNotificationRequest request, int requestID)
        {
            try
            {
                if (request == null || request.CprID <= 0 || requestID <= 0)
                    return BadRequest("Datos inválidos");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                int result = _service.HmnCandidateProcess_SetNotificationSent(request.CprID, request.CprSendNotification, requestID);

                return Ok(new
                {
                    success = result > 0,
                    rowsAffected = result,
                    CprID = request.CprID,
                    CprSendNotification = request.CprSendNotification
                });
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion
    }
}
