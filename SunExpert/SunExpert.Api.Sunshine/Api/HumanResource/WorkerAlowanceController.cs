using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Mail;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Security.Domain;


namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    public class WorkerAlowanceController : BaseApiController
    {
        // GET: WorkerAlowance
        IHumanResourceService _humanresourceService;
        public WorkerAlowanceController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }
        [HttpPost]
        [Route("api/workerallowance/")]
        public IHttpActionResult get([FromBody] HmnWorkerAllowanceCE wac, int requestID)
        {
            try
            {
                if (wac != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        wac = _humanresourceService.HmnWorkerAllowanceCERecord(wac);

                        return Ok(wac);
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
        [Route("api/workerallowance/birthday")]
        public IHttpActionResult Birthday([FromBody] HmnWorkerCE wac, int requestID)
        {
            try
            {
                if (wac != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        string body = @"<html>
                        <body>
                            <h1></h1>
                            <p></p>
                            <img src=""cid:miImagen"" />
                        </body>
                        </html>";

                        wac.NtpBirthDate = DateTime.Now;//DateTime.Parse("2024-01-04");//
                        var wacl = _humanresourceService.HmnWorkerCEBirthdayTodayMail(wac);
                        ImageHelper imageHelper = new ImageHelper();

                        foreach (var item in wacl)
                        {
                            string fullName = item.NtpName + " " + item.NtpPaternalSurname;
                            var imageBytes = imageHelper.ImageBirthday(item.NtpName, item.NtpPaternalSurname);

                            using (MemoryStream memoryStream = new MemoryStream(imageBytes))
                            {
                                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                var email = new MailMessage("notificaciones@sunshineperu.com", item.MacMail);
                                //var email = new MailMessage("notificaciones@sunshineperu.com", "jpazo@sunshineperu.com");

                                email.To.Add("jpazo@sunshineperu.com"); //
                                email.To.Add("bienestarsocial@sunshineperu.com");
                                email.Subject = "[SA] Feliz Cumpleaños " + item.NtpName;
                                email.Body = body;
                                email.BodyEncoding = System.Text.Encoding.UTF8;
                                email.IsBodyHtml = true;

                                // Crear el Attachment
                                Attachment inline = new Attachment(memoryStream, $"{fullName}.jpg", "image/jpeg");
                                inline.ContentId = "miImagen";
                                inline.ContentDisposition.Inline = true;
                                inline.ContentDisposition.DispositionType = DispositionTypeNames.Inline;

                                // Adjuntar la imagen
                                email.Attachments.Add(inline);

                                MailHelper.SendMail(email);
                            }
                        }

                        return Ok(wacl);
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
        [Route("api/workerallowance/pagination")]
        //  [Authorize]
        public IHttpActionResult HmnWorkerAllowanceByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    DataTableAdapter dta = _humanresourceService.HmnWorkerAllowanceByPagination(dtr);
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
        [Route("api/workerallowance/save")]
        public IHttpActionResult Create([FromBody] HmnWorkerAllowance wac, int requestID)
        {
            try
            {
                if (wac != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (wac.HmnMedicRest != null && wac.HmnMedicRest.Count > 0)
                        {
                            if (wac.WacID == 0)
                                wac = _humanresourceService.HmnWorkerAllowanceInsert(wac, requestID);
                            else
                                wac = _humanresourceService.HmnWorkerAllowanceUpdate(wac, requestID);

                        }
                        else
                        {
                            if (wac.WacID == 0)
                                wac = _humanresourceService.HmnWorkerAllowanceInsert(wac, requestID);
                            else
                                wac = _humanresourceService.HmnWorkerAllowanceUpdate(wac, requestID);

                        }

                        return Ok(wac);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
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
        [Route("api/workerallowance/report")]
        //  [Authorize]
        public HttpResponseMessage ReportReceive(HmnWorkerAllowanceCE obj)
        {
            DataTable dt = null;
            string fileName = "";
            string filter = "";

            if (obj.TypePayroll > 0 && obj.TypeGroup > 0) //&& obj.WacBeginDate != null && obj.WacEndDate != null 
            {
                dt = _humanresourceService.HmnWorkerAllowanceReportReceive(obj);
                fileName = "Contingecias Laborales de Permiso";
                filter = "Fecha: " +
                    (obj.WacBeginDate.HasValue ? obj.WacBeginDate.Value.ToString("dd/MM/yyyy") : "") +
                    " - " +
                    (obj.WacEndDate.HasValue ? obj.WacEndDate.Value.ToString("dd/MM/yyyy") : "");
            }
            else
            {
                dt = new DataTable();
            }
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;


        }

        [HttpPost]
        [Route("api/workerallowance/saveMassive")]
        public IHttpActionResult Create([FromBody] List<HmnWorkerAllowanceCE> hmw, int usrID)
        {
            try
            {
                if (hmw != null && usrID > 0)
                {
                    List<HmnWorkerAllowanceCE> list = new List<HmnWorkerAllowanceCE>();
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == usrID)
                    {
                        for (int i = 0; i < hmw.Count; i++)
                        {
                            HmnWorkerAllowance obj = new HmnWorkerAllowance();
                            HmnWorkerAllowanceCE ob = new HmnWorkerAllowanceCE();
                            HmnWorkerAllowanceCE dta = _humanresourceService.HmnWorkerAllowanceCE_Document(hmw[i].PrsDocumentNumber, usrID, Convert.ToString(hmw[i].WacBeginDate), hmw[i].TypeIncident);

                            if (dta.CtrStatus == 1 && dta.SecStatus == 0)
                            {

                                obj.WacID = 0;
                                obj.WkrID = dta.WkrID;
                                obj.CtrID = dta.CtrID;
                                obj.WacBullotNumber = "";
                                obj.TypeWorkerAllowance = (byte)dta.TypePayroll;
                                obj.WacBeginDate = hmw[i].WacBeginDate;
                                obj.WacEndDate = hmw[i].WacEndDate;
                                obj.WacTotalDays = hmw[i].WacTotalDays;
                                obj.WacTotalHours = hmw[i].WacTotalHours;
                                obj.TypeGroup = hmw[i].TypeGroup;
                                obj.TypeIncident = hmw[i].TypeIncident;
                                obj.WacOtherExpense = 0;
                                obj.WacFileNumber = null;
                                obj.WacObservation = "Masiva - " + dta.PrsObservation;
                                obj.WacStatus = (byte)dta.TypePayroll;
                                obj.UsrID = usrID;
                                obj.WacStartTime = null;
                                obj.WacFinalTime = null;
                                obj.TypeDeduct = 2;
                                obj.SecStatus = 1;
                                obj.UsrCreateID = usrID;
                                obj.HmnMedicRest = null;

                                _humanresourceService.HmnWorkerAllowanceInsert(obj, usrID);
                            }
                            else
                            {
                                ob.WacID = i;
                                ob.WacObservation = dta.PrsObservation;
                                ob.PrsDocumentNumber = hmw[i].PrsDocumentNumber;
                                ob.WacBeginDate = hmw[i].WacBeginDate;
                                ob.WacEndDate = hmw[i].WacEndDate;
                                list.Add(ob);
                            }
                        }
                        return Ok(list);

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }

        [HttpPost]
        [Route("api/workerallowance/birthdayDemo")]
        public IHttpActionResult BirthdayDemo(string NtpName, string NtpPaternalSurname, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        ImageHelper imageHelper = new ImageHelper();
                        var imageBytes = imageHelper.ImageBirthday(NtpName, NtpPaternalSurname);

                        if (imageBytes != null)
                        {
                            string base64Image = Convert.ToBase64String(imageBytes);
                            return Ok(new { image = base64Image });
                        }
                        else
                        {
                            return BadRequest("No se pudo generar la imagen.");
                        }
                    }
                    else
                    {
                        return Unauthorized();
                    }
                }
                return BadRequest("RequestID inválido.");
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("api/workerallowance/sendBirthday")]
        public IHttpActionResult BirthdaySend(HmnBirthday obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        string body = @"<html>
                        <body>
                            <h1></h1>
                            <p></p>
                            <img src=""cid:miImagen"" />
                        </body>
                        </html>";

                        string fullName = obj.NtpName + " " + obj.NtpPaternalSurname;
                        string base64String = obj.imgSrc.Split(',')[1];
                        byte[] imageBytes = Convert.FromBase64String(base64String);

                        using (MemoryStream memoryStream = new MemoryStream(imageBytes))
                        {
                            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                            var email = new MailMessage("notificaciones@sunshineperu.com", obj.Email);
                            //var email = new MailMessage("notificaciones@sunshineperu.com", "jpazo@sunshineperu.com");

                            //email.To.Add("jpazo@sunshineperu.com");
                            //email.To.Add("bienestarsocial@sunshineperu.com");
                            email.Subject = "[SE] Feliz Cumpleaños " + obj.NtpName;
                            email.Body = body;
                            email.BodyEncoding = System.Text.Encoding.UTF8;
                            email.IsBodyHtml = true;

                            // Crear el Attachment
                            Attachment inline = new Attachment(memoryStream, $"{fullName}.jpg", "image/jpeg");
                            inline.ContentId = "miImagen";
                            inline.ContentDisposition.Inline = true;
                            inline.ContentDisposition.DispositionType = DispositionTypeNames.Inline;

                            // Adjuntar la imagen
                            email.Attachments.Add(inline);

                            MailHelper.SendMail(email);
                        }

                        return Ok();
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
        [Route("api/workerallowance/sendBirthdayMonth")]
        public async Task<IHttpActionResult> BirthdaySendMonth(int requestID)
        {
            try
            {
                if (requestID <= 0)
                    return BadRequest("Credenciales Incorrectas");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                // Leer multipart/form-data
                if (!Request.Content.IsMimeMultipartContent())
                    return BadRequest("Formato no soportado");

                var provider = await Request.Content.ReadAsMultipartAsync();
                var formData = provider.Contents;

                // Leer campos simples
                string month = await formData[0].ReadAsStringAsync();
                string emailTo = await formData[1].ReadAsStringAsync();

                string body = $@"<html>
                            <body>
                                <p>Estimado(a):</p>
                                <p style=""max-width: 600px; text-align: justify;"">
                                    Te informamos los onomásticos de tus compañeros del mes de {month}, no olvides saludarlos y desearles muchas felicidades, que sigan cumpliendo muchos años más, de grandes oportunidades, logros y crecimiento profesional.
                                </p>
                            </body>
                        </html>";

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var email = new MailMessage("notificaciones@sunshineperu.com", emailTo);
                email.To.Add("jefaturas@sunshineperu.com");
                email.To.Add("jreyes@sunshineperu.com");
                email.To.Add("jpazo@sunshineperu.com");
                email.To.Add("desarrollador.ti@sunshineperu.com");
                email.To.Add("bienestarsocial@sunshineperu.com");
                email.Subject = "[SE] Cumpleaños " + month;
                email.Body = body;
                email.BodyEncoding = System.Text.Encoding.UTF8;
                email.IsBodyHtml = true;

                // Archivos (a partir del índice 2 en adelante)
                int counter = 1;
                for (int i = 2; i < formData.Count; i++)
                {
                    var file = formData[i];
                    var bytes = await file.ReadAsByteArrayAsync();
                    string fileName = $"Foto_{counter}.jpg";
                    Attachment attachment = new Attachment(new MemoryStream(bytes), fileName, "image/jpeg");

                    email.Attachments.Add(attachment);
                    counter++;
                }

                MailHelper.SendMail(email);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("api/workerallowance/verificationOption")]
        public IHttpActionResult HmnWorkerAllowanceCE_VerificationOption(SecOption obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _humanresourceService.HmnWorkerAllowanceCE_VerificationOption(obj, requestID);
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

    }
}