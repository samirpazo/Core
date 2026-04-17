using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.ServiceInterface;
using SunExpert.Security.Domain;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{

    [Authorize]
    [RoutePrefix("api/taskProyectPermit_v1")]
    public class TicTaskProyectPermitController : BaseApiController
    {
        private IInformationTechnologyService _informationTechnologyService;

        public TicTaskProyectPermitController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }


        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TicTaskProyectPermit_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTaskProyectPermit_P(obj);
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
        public IHttpActionResult TicTaskProyectPermit_Save(TicTaskProyectPermit obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_informationTechnologyService.TicTaskProyectPermit_Save(obj));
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

        #region 
        [HttpPost]
        [Route("UsrAllPermit")]
        public IHttpActionResult SaveAllPermit([FromBody] List<SecUserCE> usrs, int TkpID, byte TypeNivelUsr, int requestID)
        {
            try
            {
                if (TkpID > 0 && usrs != null && usrs.Count > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int usrCurrent = requestID;
                    if (usrCurrent == requestID)
                    {
                        _informationTechnologyService.SaveAllPermit(TkpID, TypeNivelUsr, usrs, requestID);

                        return Ok();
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
        #endregion

    }
}