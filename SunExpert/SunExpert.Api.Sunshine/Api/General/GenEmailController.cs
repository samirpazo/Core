
using Newtonsoft.Json.Linq;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using SunExpert.Api.Sunshine.App_Start.Jobs;
using SunExpert.Api.Sunshine.Security;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Mail;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Mime;
using System.Web;
using System.Web.Hosting;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/email")]
    public class GenEmailController : BaseApiController
    {
        public GenEmailController()
        {

        }

        //[HttpPost]
        //[Route("sendEmail")]
        //[AllowAnonymous]
        ////  [Authorize]
        //public IHttpActionResult SendMail(GenEmailCE genEmail)
        //{
        //    try
        //    {
        //        string body = @"<html>
        //                <body>
        //                     " + genEmail.bodyMail +
        //               @" </body>
        //                </html>";

        //        using (MemoryStream memoryStream = new MemoryStream(genEmail.attachmentBytes))
        //        {
        //            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //            var email = new MailMessage("notificaciones@sunshineperu.com", genEmail.emailTo); 
        //            //var email = new MailMessage("notificaciones@sunshineperu.com", "jpazo@sunshineperu.com");

        //            email.To.Add("jpazo@sunshineperu.com"); //

        //            email.Subject = genEmail.subject;
        //            email.Body = body;
        //            email.BodyEncoding = System.Text.Encoding.UTF8;
        //            email.IsBodyHtml = true;

        //            // Crear el Attachment
        //            Attachment inline = new Attachment(memoryStream, $"{genEmail.nameFile}");
        //            inline.ContentId = "AttachmentFile";
        //            inline.ContentDisposition.Inline = true;
        //            inline.ContentDisposition.DispositionType = DispositionTypeNames.Inline;

        //            // Adjuntar la imagen
        //            email.Attachments.Add(inline);

        //            MailHelper.SendMail(email);
        //        }

        //        return Ok();
        //    }
        //    catch (Exception)
        //    {
        //        return BadRequest();
        //    }

        //}

        [HttpPost]
        [Route("sendSms")]
        [Authorize]
        [IpWhitelist]
        public IHttpActionResult SendSms(GenSmsCE genSms)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(genSms?.phoneNumber) || string.IsNullOrWhiteSpace(genSms?.message))
                {
                    return BadRequest("Número o mensaje no pueden estar vacíos.");
                }

                // Credenciales de Twilio (Leídas desde web.config)
                string accountSid = System.Configuration.ConfigurationManager.AppSettings["TwilioAccountSid"];
                string authToken = System.Configuration.ConfigurationManager.AppSettings["TwilioAuthToken"];
                string twilioPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TwilioPhoneNumber"];

                using (var client = new HttpClient())
                {
                    var byteArray = System.Text.Encoding.ASCII.GetBytes($"{accountSid}:{authToken}");
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    var content = new FormUrlEncodedContent(new[]
                    {
                        new KeyValuePair<string, string>("To", genSms.phoneNumber),
                        new KeyValuePair<string, string>("From", twilioPhoneNumber),
                        new KeyValuePair<string, string>("Body", genSms.message)
                    });

                    var response = client.PostAsync($"https://api.twilio.com/2010-04-01/Accounts/{accountSid}/Messages.json", content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        return Ok(new { success = true, message = "SMS enviado correctamente" });
                    }
                    else
                    {
                        var errorResponse = response.Content.ReadAsStringAsync().Result;
                        return BadRequest($"Error de Twilio: {errorResponse}");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al enviar SMS: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("sendWhatsapp")]
        [Authorize]
        public IHttpActionResult SendWhatsapp(GenWhatsappCE genWhatsapp)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(genWhatsapp?.number) || string.IsNullOrWhiteSpace(genWhatsapp?.message))
                {
                    return BadRequest("Número o mensaje no pueden estar vacíos.");
                }

                // El microservicio corre localmente o en la URL definida en Web.config
                string whatsappGatewayUrl = System.Configuration.ConfigurationManager.AppSettings["WhatsAppGatewayUrl"] ?? "http://localhost:3001/send-otp";
                string whatsappApiKey = System.Configuration.ConfigurationManager.AppSettings["WhatsAppApiKey"];

                using (var client = new HttpClient())
                {
                    if (!string.IsNullOrEmpty(whatsappApiKey))
                    {
                        client.DefaultRequestHeaders.Add("x-api-key", whatsappApiKey);
                    }

                    var json = Newtonsoft.Json.JsonConvert.SerializeObject(genWhatsapp);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    // Realizamos el POST al Gateway de WhatsApp configurado
                    var response = client.PostAsync(whatsappGatewayUrl, content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        return Ok(new { success = true, message = "WhatsApp enviado correctamente" });
                    }
                    else
                    {
                        var errorResponse = response.Content.ReadAsStringAsync().Result;
                        return BadRequest($"Error del Gateway de WhatsApp: {errorResponse}");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al enviar WhatsApp: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("sendWhatsappTemplate")]
        [Authorize]
        public IHttpActionResult SendWhatsappTemplate(GenWhatsappTemplateCE genWhatsapp)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(genWhatsapp?.number) || string.IsNullOrWhiteSpace(genWhatsapp?.templateId))
                {
                    return BadRequest("Número o ID de plantilla no pueden estar vacíos.");
                }

                string gatewayUrl = (System.Configuration.ConfigurationManager.AppSettings["WhatsAppGatewayUrl"] ?? "http://localhost:3001/send-otp").Replace("/send-otp", "/send-template");
                string whatsappApiKey = System.Configuration.ConfigurationManager.AppSettings["WhatsAppApiKey"];

                using (var client = new HttpClient())
                {
                    if (!string.IsNullOrEmpty(whatsappApiKey))
                    {
                        client.DefaultRequestHeaders.Add("x-api-key", whatsappApiKey);
                    }

                    // Preparamos el payload mapeando paramsValues a 'params' que espera el gateway
                    var payload = new
                    {
                        number = genWhatsapp.number,
                        templateId = genWhatsapp.templateId,
                        @params = genWhatsapp.paramsValues
                    };

                    var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    var response = client.PostAsync(gatewayUrl, content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        return Ok(new { success = true, message = "Plantilla de WhatsApp enviada correctamente" });
                    }
                    else
                    {
                        var errorResponse = response.Content.ReadAsStringAsync().Result;
                        return BadRequest($"Error del Gateway: {errorResponse}");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al enviar plantilla: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("sendWhatsappMedia")]
        [Authorize]
        public IHttpActionResult SendWhatsappMedia(GenWhatsappMediaCE genWhatsappMedia)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(genWhatsappMedia?.number) || genWhatsappMedia?.fileBytes == null)
                {
                    return BadRequest("Número o archivo no pueden estar vacíos.");
                }

                string gatewayUrl = (System.Configuration.ConfigurationManager.AppSettings["WhatsAppGatewayUrl"] ?? "http://localhost:3001/send-otp").Replace("/send-otp", "/send-media");
                string whatsappApiKey = System.Configuration.ConfigurationManager.AppSettings["WhatsAppApiKey"];

                using (var client = new HttpClient())
                {
                    if (!string.IsNullOrEmpty(whatsappApiKey))
                    {
                        client.DefaultRequestHeaders.Add("x-api-key", whatsappApiKey);
                    }

                    using (var content = new MultipartFormDataContent())
                    {
                        content.Add(new StringContent(genWhatsappMedia.number), "number");

                        if (!string.IsNullOrEmpty(genWhatsappMedia.caption))
                            content.Add(new StringContent(genWhatsappMedia.caption), "caption");

                        if (!string.IsNullOrEmpty(genWhatsappMedia.mimetype))
                            content.Add(new StringContent(genWhatsappMedia.mimetype), "mimetype");

                        var fileContent = new ByteArrayContent(genWhatsappMedia.fileBytes);
                        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(genWhatsappMedia.mimetype ?? "application/octet-stream");

                        content.Add(fileContent, "file", genWhatsappMedia.fileName ?? "archivo");

                        var response = client.PostAsync(gatewayUrl, content).Result;

                        if (response.IsSuccessStatusCode)
                        {
                            return Ok(new { success = true, message = "Archivo de WhatsApp enviado correctamente" });
                        }
                        else
                        {
                            var errorResponse = response.Content.ReadAsStringAsync().Result;
                            return BadRequest($"Error del Gateway: {errorResponse}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al enviar archivo: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("sendEmailU")]
        [Authorize]
        public IHttpActionResult SendMailU(GenEmailCE genEmail)
        {
            try
            {
                string body = $@"
            <html>
                <body>
                    {genEmail.bodyMail}
                </body>
            </html>";

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (var email = new MailMessage("notificaciones@sunshineperu.com", genEmail.emailTo))
                {
                    // email.To.Add("jpazo@sunshineperu.com");

                    email.Subject = genEmail.subject;
                    email.Body = body;
                    email.BodyEncoding = System.Text.Encoding.UTF8;
                    email.IsBodyHtml = true;

                    // 1. Añadir el archivo simple si existe (compatibilidad con servicios anteriores)
                    if (genEmail.attachmentBytes != null && genEmail.attachmentBytes.Length > 0)
                    {
                        var memoryStream = new MemoryStream(genEmail.attachmentBytes);
                        var attachment = new Attachment(memoryStream, genEmail.nameFile ?? "archivo_sin_nombre");
                        attachment.ContentId = "AttachmentFile";
                        attachment.ContentDisposition.Inline = true;
                        attachment.ContentDisposition.DispositionType = DispositionTypeNames.Inline;

                        email.Attachments.Add(attachment);
                    }

                    // 2. Añadir los múltiples archivos si existen (nuevo AccessControl doble foto)
                    if (genEmail.attachments != null && genEmail.attachments.Count > 0)
                    {
                        foreach (var file in genEmail.attachments)
                        {
                            if (file.attachmentBytes != null && file.attachmentBytes.Length > 0)
                            {
                                var memoryStream = new MemoryStream(file.attachmentBytes);
                                var attachment = new Attachment(memoryStream, file.nameFile ?? "archivo_sin_nombre");
                                attachment.ContentId = "AttachmentFile_" + Guid.NewGuid().ToString();
                                attachment.ContentDisposition.Inline = true;
                                attachment.ContentDisposition.DispositionType = DispositionTypeNames.Inline;

                                email.Attachments.Add(attachment);
                            }
                        }
                    }

                    MailHelper.SendMail(email);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                // Sería ideal loguear el error para diagnóstico
                return BadRequest($"Error al enviar correo: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("sendEmail")]
        [AllowAnonymous]
        public IHttpActionResult SendMail(GenEmailCE genEmail)
        {
            try
            {
                string body = $@"
            <html>
                <body>
                    {genEmail.bodyMail}
                </body>
            </html>";

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (var email = new MailMessage("notificaciones@sunshineperu.com", genEmail.emailTo))
                {
                    // email.To.Add("jpazo@sunshineperu.com");

                    email.Subject = genEmail.subject;
                    email.Body = body;
                    email.BodyEncoding = System.Text.Encoding.UTF8;
                    email.IsBodyHtml = true;

                    // 1. Añadir el archivo simple si existe (compatibilidad con servicios anteriores)
                    if (genEmail.attachmentBytes != null && genEmail.attachmentBytes.Length > 0)
                    {
                        var memoryStream = new MemoryStream(genEmail.attachmentBytes);
                        var attachment = new Attachment(memoryStream, genEmail.nameFile ?? "archivo_sin_nombre");
                        attachment.ContentId = "AttachmentFile";
                        attachment.ContentDisposition.Inline = true;
                        attachment.ContentDisposition.DispositionType = DispositionTypeNames.Inline;

                        email.Attachments.Add(attachment);
                    }

                    // 2. Añadir los múltiples archivos si existen (nuevo AccessControl doble foto)
                    if (genEmail.attachments != null && genEmail.attachments.Count > 0)
                    {
                        foreach (var file in genEmail.attachments)
                        {
                            if (file.attachmentBytes != null && file.attachmentBytes.Length > 0)
                            {
                                var memoryStream = new MemoryStream(file.attachmentBytes);
                                var attachment = new Attachment(memoryStream, file.nameFile ?? "archivo_sin_nombre");
                                attachment.ContentId = "AttachmentFile_" + Guid.NewGuid().ToString();
                                attachment.ContentDisposition.Inline = true;
                                attachment.ContentDisposition.DispositionType = DispositionTypeNames.Inline;

                                email.Attachments.Add(attachment);
                            }
                        }
                    }

                    MailHelper.SendMail(email);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                // Sería ideal loguear el error para diagnóstico
                return BadRequest($"Error al enviar correo: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("sendEmailWithAttach")]
        [AllowAnonymous]
        public IHttpActionResult SendMailWithAttach()
        {
            try
            {
                JObject payload = ReadPayloadFromRequest();

                var genEmail = BuildEmailFromPayload(payload);

                if (genEmail == null || string.IsNullOrWhiteSpace(genEmail.emailTo))
                    return BadRequest("Datos inválidos");

                genEmail.emailTo = genEmail.emailTo.Trim();
                string jobId = GenEmailWithAttachJob.Enqueue(genEmail);

                return Ok(new
                {
                    queued = true,
                    jobId
                });
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al enviar correo: {ex.Message}");
            }
        }

        private JObject ReadPayloadFromRequest()
        {
            var rawBody = Request?.Content?.ReadAsStringAsync().Result;
            if (string.IsNullOrWhiteSpace(rawBody))
                return null;

            rawBody = rawBody.Trim();

            try
            {
                if (rawBody.StartsWith("{") || rawBody.StartsWith("["))
                    return JObject.Parse(rawBody);
            }
            catch
            {
            }

            try
            {
                var parsed = HttpUtility.ParseQueryString(rawBody);
                var jsonField = parsed["payload"] ?? parsed["data"] ?? parsed["model"];

                if (!string.IsNullOrWhiteSpace(jsonField))
                {
                    return JObject.Parse(jsonField);
                }

                var fallbackObject = new JObject();
                foreach (string key in parsed.AllKeys)
                {
                    if (string.IsNullOrWhiteSpace(key)) continue;
                    fallbackObject[key] = parsed[key];
                }

                if (fallbackObject.HasValues)
                    return fallbackObject;
            }
            catch
            {
            }

            return null;
        }

        private static GenEmailCE BuildEmailFromPayload(JObject payload)
        {
            if (payload == null)
                return null;

            var email = new GenEmailCE
            {
                emailTo = payload.Value<string>("emailTo"),
                subject = payload.Value<string>("subject"),
                bodyMail = payload.Value<string>("bodyMail"),
                nameFile = payload.Value<string>("nameFile"),
                attachmentBytes = ParseByteArray(payload["attachmentBytes"]),
                attachments = new List<AttachmentFileCE>()
            };

            var attachmentsToken = payload["attachments"] as JArray;
            if (attachmentsToken != null)
            {
                foreach (var item in attachmentsToken)
                {
                    if (!(item is JObject attachmentObject))
                        continue;

                    email.attachments.Add(new AttachmentFileCE
                    {
                        nameFile = attachmentObject.Value<string>("nameFile"),
                        attachmentBytes = ParseByteArray(attachmentObject["attachmentBytes"])
                    });
                }
            }

            var includeDefaultTemplateAttachments = payload.Value<bool?>("includeDefaultTemplateAttachments") ?? false;
            if (includeDefaultTemplateAttachments)
            {
                email.attachments.AddRange(LoadDefaultTemplateAttachments());
            }

            return email;
        }

        private static List<AttachmentFileCE> LoadDefaultTemplateAttachments()
        {
            var result = new List<AttachmentFileCE>();

            try
            {
                var templatesPath = HostingEnvironment.MapPath("~/Templates");
                if (string.IsNullOrWhiteSpace(templatesPath) || !Directory.Exists(templatesPath))
                    return result;

                var defaultPdfPaths = Directory.GetFiles(templatesPath, "*.pdf", SearchOption.TopDirectoryOnly)
                    .OrderBy(Path.GetFileName)
                    .ToList();

                foreach (var pdfPath in defaultPdfPaths)
                {
                    byte[] bytes = File.ReadAllBytes(pdfPath);
                    if (bytes == null || bytes.Length == 0)
                        continue;

                    result.Add(new AttachmentFileCE
                    {
                        attachmentBytes = bytes,
                        nameFile = Path.GetFileName(pdfPath)
                    });
                }
            }
            catch
            {
                return result;
            }

            return result;
        }

        private static byte[] ParseByteArray(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null)
                return null;

            if (token.Type == JTokenType.String)
            {
                var base64 = token.Value<string>();
                if (string.IsNullOrWhiteSpace(base64))
                    return null;

                try
                {
                    return Convert.FromBase64String(base64);
                }
                catch
                {
                    return null;
                }
            }

            if (token is JArray byteArray)
            {
                var bytes = new byte[byteArray.Count];
                for (int i = 0; i < byteArray.Count; i++)
                {
                    bytes[i] = (byte)byteArray[i].Value<int>();
                }
                return bytes;
            }

            return null;
        }


        [HttpPost]
        [Route("verifyRecaptcha")]
        [AllowAnonymous]
        public IHttpActionResult VerifyRecaptcha([FromBody] GenToken token)
        {
            try
            {
                if (token == null || string.IsNullOrWhiteSpace(token.Value))
                {
                    return Content(HttpStatusCode.BadRequest, new
                    {
                        success = false,
                        message = "Token de reCAPTCHA no proporcionado"
                    });
                }

                // Clave secreta (guárdala en el web.config o en una variable de entorno)
                string secretKey = System.Configuration.ConfigurationManager.AppSettings["RecaptchaSecretKey"];

                using (var client = new HttpClient())
                {
                    var values = new Dictionary<string, string>
            {
                { "secret", secretKey },
                { "response", token.Value }
            };

                    var content = new FormUrlEncodedContent(values);
                    var response = client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content).Result;
                    var responseString = response.Content.ReadAsStringAsync().Result;

                    dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(responseString);

                    if (result.success == true)
                    {
                        return Ok(new
                        {
                            success = true,
                            message = "Verificación exitosa"
                        });
                    }
                    else
                    {
                        return Content(HttpStatusCode.BadRequest, new
                        {
                            success = false,
                            message = "Verificación fallida",
                            errors = result["error-codes"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, new
                {
                    success = false,
                    message = "Error al verificar reCAPTCHA",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("verifyRecaptchaV3")]
        [AllowAnonymous]
        public IHttpActionResult VerifyRecaptchaV3(string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    return Content(HttpStatusCode.BadRequest, new
                    {
                        success = false,
                        message = "Token de reCAPTCHA no proporcionado"
                    });
                }

                // Clave secreta para v3
                string secretKey = System.Configuration.ConfigurationManager.AppSettings["RecaptchaSecretKeyV3"];

                using (var client = new HttpClient())
                {
                    var values = new Dictionary<string, string>
                    {
                        { "secret", secretKey },
                        { "response", token }
                    };

                    var content = new FormUrlEncodedContent(values);
                    var response = client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content).Result;
                    var responseString = response.Content.ReadAsStringAsync().Result;

                    dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(responseString);

                    if (result.success == true)
                    {
                        // Para v3, evaluamos también el score
                        double score = result.score != null ? (double)result.score : 0;
                        if (score >= 0.5)
                        {
                            return Ok(new
                            {
                                success = true,
                                score = score,
                                message = "Verificación exitosa"
                            });
                        }
                        else
                        {
                            return Content(HttpStatusCode.BadRequest, new
                            {
                                success = false,
                                score = score,
                                message = "Score muy bajo, posible bot"
                            });
                        }
                    }
                    else
                    {
                        return Content(HttpStatusCode.BadRequest, new
                        {
                            success = false,
                            message = "Verificación fallida",
                            errors = result["error-codes"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, new
                {
                    success = false,
                    message = "Error al verificar reCAPTCHA",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("verifyRecaptchaV3_Utilities")]
        [AllowAnonymous]
        public IHttpActionResult VerifyRecaptchaV3_Utilities(string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    return Content(HttpStatusCode.BadRequest, new
                    {
                        success = false,
                        message = "Token de reCAPTCHA no proporcionado"
                    });
                }

                // Clave secreta para v3
                string secretKey = System.Configuration.ConfigurationManager.AppSettings["RecaptchaSecretKeyV3_Utilities"];

                using (var client = new HttpClient())
                {
                    var values = new Dictionary<string, string>
                    {
                        { "secret", secretKey },
                        { "response", token }
                    };

                    var content = new FormUrlEncodedContent(values);
                    var response = client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content).Result;
                    var responseString = response.Content.ReadAsStringAsync().Result;

                    dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(responseString);

                    if (result.success == true)
                    {
                        // Para v3, evaluamos también el score
                        double score = result.score != null ? (double)result.score : 0;
                        if (score >= 0.5)
                        {
                            return Ok(new
                            {
                                success = true,
                                score = score,
                                message = "Verificación exitosa"
                            });
                        }
                        else
                        {
                            return Content(HttpStatusCode.BadRequest, new
                            {
                                success = false,
                                score = score,
                                message = "Score muy bajo, posible bot"
                            });
                        }
                    }
                    else
                    {
                        return Content(HttpStatusCode.BadRequest, new
                        {
                            success = false,
                            message = "Verificación fallida",
                            errors = result["error-codes"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, new
                {
                    success = false,
                    message = "Error al verificar reCAPTCHA",
                    error = ex.Message
                });
            }
        }
    }
}