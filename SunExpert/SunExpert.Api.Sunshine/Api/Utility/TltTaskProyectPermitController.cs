using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.Security.Domain;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Utility
{
    [Authorize]
    [RoutePrefix("api/taskProyectPermit")]
    public class TltTaskProyectPermitController : BaseApiController
    {
        private IUtilityService _utilityService;
        public TltTaskProyectPermitController(IUtilityService utilityService)
        {
            this._utilityService = utilityService;
        }

        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TltTaskProyectPermit_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _utilityService.TltTaskProyectPermit_P(obj);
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
        public IHttpActionResult TltTaskProyectPermit_Save(TltTaskProyectPermit obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_utilityService.TltTaskProyectPermit_Save(obj));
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
                        _utilityService.SaveAllPermit(TkpID, TypeNivelUsr, usrs, requestID);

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