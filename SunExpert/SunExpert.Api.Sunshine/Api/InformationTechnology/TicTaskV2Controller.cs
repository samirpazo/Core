using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{
    [Authorize]
    [RoutePrefix("api/task_v2")]
    public class TicTaskV2Controller : BaseApiController
    {
        private IInformationTechnologyService _informationTechnologyService;

        public TicTaskV2Controller(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }

        #region Paginación (reutiliza la misma lógica del v1)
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
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Guardar tarea (reutiliza save del v1)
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
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Backlog
        [HttpPost]
        [Route("backlog")]
        public IHttpActionResult TicTaskBacklog_L(TicTaskBacklogFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTaskBacklog_L(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Tareas de un Sprint
        [HttpPost]
        [Route("sprintTasks")]
        public IHttpActionResult TicTaskBySprint_L(TicTaskBacklogFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicTaskBacklog_L(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Actualizar orden (drag & drop)
        [HttpPost]
        [Route("updateOrder")]
        public IHttpActionResult TicTask_UpdateOrder(TicTaskBacklogCE obj, int requestID)
        {
            try
            {
                if (obj != null && obj.TskID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTask_UpdateOrder(
                            obj.TskID.Value, obj.TskOrder ?? 0, obj.TskSprintID, requestID);
                        return Ok(model);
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
        #endregion

        #region Mover a Sprint
        [HttpPost]
        [Route("moveToSprint")]
        public IHttpActionResult TicTask_MoveToSprint(TicTaskBacklogCE obj, int requestID)
        {
            try
            {
                if (obj != null && obj.TskID > 0 && obj.TskSprintID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTask_MoveToSprint(
                            obj.TskID.Value, obj.TskSprintID.Value, requestID);
                        return Ok(model);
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
        #endregion

        #region Mover a Backlog
        [HttpPost]
        [Route("moveToBacklog")]
        public IHttpActionResult TicTask_MoveToBacklog(TicTaskBacklogCE obj, int requestID)
        {
            try
            {
                if (obj != null && obj.TskID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTask_MoveToBacklog(
                            obj.TskID.Value, requestID);
                        return Ok(model);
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
        #endregion

        #region Task File
        [HttpPost]
        [Route("filePagination")]
        public IHttpActionResult TicTaskFile_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTaskFile_P(obj);
                        return Ok(model);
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
        [Route("fileSave")]
        public IHttpActionResult TicTaskFile_Save(TicTaskFile obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_informationTechnologyService.TicTaskFile_Save(obj));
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
        #endregion
    }
}
