using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Mail;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
using System.Net.Mail;
using System.Net.Mime;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Data;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnVacations")]
    public class HmnVacationsController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnVacationsController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnVacations_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _humanresourceService.HmnVacations_P(dtr);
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

        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnVacations_S(HmnVacations obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var status = _humanresourceService.HmnVacations_S(obj);
                    return Ok(status);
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
        [Route("list")]
        public IHttpActionResult HmnVacations_L(string textSearch, byte isAdmin, int NtpID, int PstID, int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    var dta = _humanresourceService.HmnVacations_L(textSearch, isAdmin, NtpID, PstID);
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

        [HttpPost]
        [Route("listEvent")]
        public IHttpActionResult HmnVacations_LE(DateTime firstFormattedDate, DateTime lastFormattedDate, int isAdmin, int PstID, int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    var dta = _humanresourceService.HmnVacations_LE(firstFormattedDate, lastFormattedDate, isAdmin, PstID);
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

        public HttpResponseMessage HmnVacationsReport_ConvertExcel(List<HmnVacationsDetailExcelCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = CrystalHelper.ConvertToDev(obj);

                    fileName = "Reporte de Vacaciones";
                    filter = "";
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
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }

        [HttpPost]
        [Route("SendMail")]
        public IHttpActionResult SendMail(HmnVacationsReportFilter filter, int requestID)
        {
            try
            {
                string body = filter.EmailBody;

                List<HmnVacationsExcelCE> respList = _humanresourceService.HmnVacations_LS(filter);

                foreach (var item in respList)
                {
                    List<HmnVacationsDetailExcelCE> respListDetail = _humanresourceService.HmnVacations_LSD(item.PstBossID, filter.VcdBeginDate, filter.VcdEndDate);

                    var excelGenerado = HmnVacationsReport_ConvertExcel(respListDetail, requestID);

                    if (excelGenerado.Content == null)
                    {
                        return BadRequest("No se pudo generar el archivo Excel.");
                    }

                    using (var stream = excelGenerado.Content.ReadAsStreamAsync().Result)
                    {
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        var email = new MailMessage("notificaciones@sunshineperu.com", item.EMAIL);
                        email.To.Add("jpazo@sunshineperu.com");
                        email.Subject = filter.Affair;
                        email.Body = body;
                        email.BodyEncoding = System.Text.Encoding.UTF8;
                        email.IsBodyHtml = true;

                        // Adjuntar el Excel generado
                        var attachment = new Attachment(stream, "ReporteVacaciones.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                        email.Attachments.Add(attachment);

                        // Enviar el correo
                        MailHelper.SendMail(email);
                    }
                }

                return Ok("Correo enviado correctamente con el Excel adjunto.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("listS")]
        public IHttpActionResult HmnVacations_LS(HmnVacationsReportFilter filter, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var dta = _humanresourceService.HmnVacations_LS(filter);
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

        [HttpPost]
        [Route("listDetail")]
        public IHttpActionResult HmnVacations_LSD(int PstBossID, DateTime VcdBeginDate, DateTime VcdEndDate, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var dta = _humanresourceService.HmnVacations_LSD(PstBossID, VcdBeginDate, VcdEndDate);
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
    }
}