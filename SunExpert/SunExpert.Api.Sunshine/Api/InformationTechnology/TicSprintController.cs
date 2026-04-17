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
    [RoutePrefix("api/sprint")]
    public class TicSprintController : BaseApiController
    {
        private IInformationTechnologyService _informationTechnologyService;

        public TicSprintController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }

        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TicSprint_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicSprint_P(obj);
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

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TicSprint_Save(TicSprint obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        return Ok(_informationTechnologyService.TicSprint_Save(obj));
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

        #region Listar
        [HttpPost]
        [Route("list")]
        public IHttpActionResult TicSprint_L(TicSprintFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicSprint_L(obj);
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

        #region Activar Sprint
        [HttpPost]
        [Route("activate")]
        public IHttpActionResult TicSprint_Activate(TicSprintCE obj, int requestID)
        {
            try
            {
                if (obj != null && obj.TspID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicSprint_Activate(obj.TspID, requestID);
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

        #region Completar Sprint
        [HttpPost]
        [Route("complete")]
        public IHttpActionResult TicSprint_Complete(TicSprintCE obj, int requestID)
        {
            try
            {
                if (obj != null && obj.TspID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicSprint_Complete(obj.TspID, requestID);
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

        #region Asignar tarea a sprint
        [HttpPost]
        [Route("assignTask")]
        public IHttpActionResult TicTask_AssignTask(TicSprintTask obj, int requestID)
        {
            try
            {
                if (obj != null && obj.TskID > 0 && obj.TspID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTask_AssignTask((int) obj.TskID,(int) obj.TspID, requestID);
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

        #region Tarea de un sprint
        [HttpPost]
        [Route("getTasksBySprint")]
        public IHttpActionResult TicTask_GetTasksBySprint(TicSprintFilter obj, int requestID)
        {
            try
            {
                if (obj != null && obj.TspID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTask_GetTasksBySprint(obj);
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

        #region Remover tarea de sprint
        [HttpPost]
        [Route("removeTaskFromSprint")]
        public IHttpActionResult TicTask_RemoveTask(TicSprintTask obj, int requestID)
        {
            try
            {
                if (obj != null && obj.TskID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTask_RemoveTask(obj, requestID);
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

        #region obtener columnas para kanban
        [HttpPost]
        [Route("getBoardColumns")]
        public IHttpActionResult TicSprint_GetBoardColumns(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicSprint_GetBoardColumns();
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
    }
}
