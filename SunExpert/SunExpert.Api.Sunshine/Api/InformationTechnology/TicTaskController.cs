using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Mail;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{

    [Authorize]
    [RoutePrefix("api/task_v1")]
    public class TicTaskController : BaseApiController
    {

        private IInformationTechnologyService _informationTechnologyService;

        public TicTaskController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }


        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TicTask_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTask_P(obj);
                        return Ok(model);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");

            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Listar tarea por estado
        [HttpPost]
        [Route("taskbystatus")]
        public IHttpActionResult TicStatusTrello_List(TicProjectCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicStatusTrello_List(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TicTask_Save(TicTask obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_informationTechnologyService.TicTask_Save(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region Guardar Masivo
        [HttpPost]
        [Route("saveMassive")]
        public IHttpActionResult TicTask_SaveMassive(List<TicTask> tasks, int requestID)
        {
            try
            {
                if (tasks != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_informationTechnologyService.TicTask_SaveMassive(tasks));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region Personal de TI
        [HttpPost]
        [Route("ticworkers")]
        public IHttpActionResult TicPerson_SearchByArea(TicTaskFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicPerson_SearchByArea(obj);
                        return Ok(model);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region sendEmail
        [HttpPost]
        [Route("sendmail")]
        public async Task<IHttpActionResult> GetEmailsAsync(TicTaskCE ticTask, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        // _informationTechnologyService.IteEquipmentAssignment_AssignQr(teaID);
                        //EmailHelper.Configuration();


                        return Ok();
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region tickets por mes
        [HttpPost]
        [Route("ticketbymonth")]
        public IHttpActionResult TicTask_TicketByMonth(TicTaskFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTask_TicketByMonth(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region tickets por responsable
        [HttpPost]
        [Route("ticketbyresponsible")]
        public IHttpActionResult TicTask_ByResponsible(TicTaskFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTask_ByResponsible(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region tickets por area
        [HttpPost]
        [Route("ticketbyarea")]
        public IHttpActionResult TicTask_ByArea(TicTaskFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTask_ByArea(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion


        #region tickets summary
        [HttpPost]
        [Route("ticketSummary")]
        public IHttpActionResult TicTaskSummary(TicTaskFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTaskSummary(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion
        #region Personal de TI
        [HttpPost]
        [Route("ticproyect")]
        public IHttpActionResult TicProyect_SearchByArea(TicTaskFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicProyect_SearchByArea(obj);
                        return Ok(model);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion
        #region Search areaname
        [HttpPost]
        [Route("areabyname")]
        public IHttpActionResult area_SearchByAreaName(GenAreaFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.area_SearchByAreaName(obj);
                        return Ok(model);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion
        #region tickets de los ultimos 6 meses
        [HttpPost]
        [Route("ticketbylastmonth")]
        public IHttpActionResult TicTask_LastMonth(TicTaskFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTask_LastMonth(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region Objetivos por proyecto
        [HttpPost]
        [Route("ticTargetbyProy")]
        public IHttpActionResult TicTaskTarget_byProyect(TictaskProyectTarget obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTaskTarget_byProyect(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region listado condition
        [HttpPost]
        [Route("ticConditionByTask")]
        public IHttpActionResult TicCondition_byTask(TicTaskCondition obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicCondition_byTask(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion
        #region Guardar
        [HttpPost]
        [Route("saveCondition")]
        public IHttpActionResult TicCondition_Save(TicTaskCondition obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_informationTechnologyService.TicCondition_Save(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion


        [HttpPost]
        [Route("TicTaskConditionTask")]
        public IHttpActionResult TicTaskCondition_Up(TicTaskConditionCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTaskCondition_Task(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #region listado condition
        [HttpPost]
        [Route("tictaskBystatusTask")]
        public IHttpActionResult TicTask_byTskStatus(TicTaskCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTask_byTskStatus(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion
        #region tickets General summary
        [HttpPost]
        [Route("ticketGeneralSummary")]
        public IHttpActionResult TicTasGeneralkSummary(TicTaskFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTaskGeneralSummary(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion
        #region convertir a excel los datos para exportar flujo de camion
        [HttpPost]
        [Route("convertexcel")]
        public HttpResponseMessage TicTaskCE_ConvertExcel(List<TicTaskUnloadExcelCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    //dt = ConvertToDataTable.ToDataTable(obj);
                    dt = CrystalHelper.ConvertToDev(obj);

                    fileName = "Reporte General de Tareas Activas";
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
        #endregion

        [HttpPost]
        [Route("listHistory")]
        public IHttpActionResult TicTaskHistory_L(TicTaskCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _informationTechnologyService.TicTaskHistory_L(obj);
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
        [Route("transfer")]
        public IHttpActionResult TicTask_Transfer(TicTaskCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _informationTechnologyService.TicTask_Transfer(obj);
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
        [Route("SendMailTicket")]
        public IHttpActionResult SendMailTicket(TicTaskSendEmailFilter filter, int requestID)
        {
            try
            {
                string body = filter.EmailBody;

                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    var email = new MailMessage("notificaciones@sunshineperu.com", filter.EmailPrs);
                    email.Subject = filter.Affair;
                    email.Body = body;
                    email.BodyEncoding = System.Text.Encoding.UTF8;
                    email.IsBodyHtml = true;

                    // Enviar el correo
                    MailHelper.SendMail(email);              

                return Ok("Correo enviado correctamente con el Excel adjunto.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        #region subTasksByParent: Listar las subtareas de una tarea padre
        [HttpPost]
        [Route("subTasksByParent")]
        public IHttpActionResult TicTask_SubTasksByParent(TicTaskCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var dta = _informationTechnologyService.TicTask_SubTasksByParent(obj);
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
        #endregion
    }
}