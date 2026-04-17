using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.Domain.Filter;
using SunExpert.Utility.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Utility
{
    [Authorize]
    [RoutePrefix("api/taskProyect")]
    public class TltTaskProyectController : BaseApiController
    {
        private IUtilityService _utilityService;
        public TltTaskProyectController(IUtilityService utilityService)
        {
            this._utilityService = utilityService;
        }

        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TltTaskProyect_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {

                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _utilityService.TltTaskProyect_P(obj, requestID);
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

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TltTaskProyect_Save(TltTaskProyect obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_utilityService.TltTaskProyect_Save(obj));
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
        public IHttpActionResult TltPerson_SearchByArea(TltTaskFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _utilityService.TltPerson_SearchByArea(obj);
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
    }
}