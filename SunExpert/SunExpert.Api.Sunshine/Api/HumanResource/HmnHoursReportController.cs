using System;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.ServiceInterface;
using System.Data;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain;
using System.Collections.Generic;
using SunExpert.Helper.Mail;
using System.IO;
using System.Net.Mime;
using System.Net;
using System.Net.Mail;
using SunExpert.General.Domain;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnHoursReport")]
    public class HmnHoursReportController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        private IHttpActionResult status;
        public HmnHoursReportController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnHoursReport_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        status = Ok(_humanresourceService.HmnHoursReport_P(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciañes Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }
                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnHoursReport_Save(HmnHoursReport obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_humanresourceService.HmnHoursReport_Save(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        public HttpResponseMessage HmnHoursReport_ConvertExcel(List<HmnHoursReportExcelCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = CrystalHelper.ConvertToDev(obj);

                    fileName = "Reporte de Horas";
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
        public IHttpActionResult SendMail(HmnHoursReportFilter filter, int requestID)
        {
            try
            {

                string body = filter.EmailBody;

                List<HmnHoursReportCE> respList = _humanresourceService.HmnHoursReport_L(filter);

                foreach (var item in respList)
                {
                    List<HmnHoursReportExcelCE> respListDetail = _humanresourceService.HmnHoursReport_LD(item.HrtDocument, filter.HrtBeginDate, filter.HrtEndDate);

                    var excelGenerado = HmnHoursReport_ConvertExcel(respListDetail, requestID);

                    if (excelGenerado.Content == null)
                    {
                        return BadRequest("No se pudo generar el archivo Excel.");
                    }

                    using (var stream = excelGenerado.Content.ReadAsStreamAsync().Result)
                    {
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        var email = new MailMessage("notificaciones@sunshineperu.com", item.EMAIL);
                        //email.To.Add("jpazo@sunshineperu.com");
                        email.Subject = filter.Affair;
                        email.Body = body;
                        email.BodyEncoding = System.Text.Encoding.UTF8;
                        email.IsBodyHtml = true;

                        // Adjuntar el Excel generado
                        var attachment = new Attachment(stream, "ReporteHoras.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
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
        [Route("list")]
        public IHttpActionResult HmnHoursReport_L(HmnHoursReportFilter filter)
        {
            try
            {
                status = Ok(_humanresourceService.HmnHoursReport_L(filter));

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("listDetail")]
        public IHttpActionResult HmnHoursReport_LD(string HrtDocument, DateTime? HrtBeginDate, DateTime? HrtEndDate)
        {
            try
            {
                status = Ok(_humanresourceService.HmnHoursReport_LD(HrtDocument, HrtBeginDate, HrtEndDate));

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("convertexcel")]
        public HttpResponseMessage HmnHoursReport_ConvertExcel(HmnHoursReportUnique obj, int requestID)
        {
            try
            {
                List<HmnHoursReportExcelCE> respListDetail = _humanresourceService.HmnHoursReport_LD(obj.PrsDocumentNumber, obj.HrtBeginDate, obj.HrtEndDate);

                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = CrystalHelper.ConvertToDev(respListDetail);

                    fileName = "Reporte de Horas";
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
    }
}