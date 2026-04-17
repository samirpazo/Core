using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Filter;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [RoutePrefix("api/personVisit")]
    public class GenPersonVisitController : BaseApiController
    {
        private IGeneralService _generalService;

        public GenPersonVisitController(IGeneralService _generalService)
        {
            this._generalService = _generalService;
        }

        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult GenPersonVisit_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _generalService.GenPersonVisit_P(obj);
                        return Ok(model);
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

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult GenPersonVisit_Save(GenPersonVisit obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_generalService.GenPersonVisit_Save(obj));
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

        #region Guardado Masivo
        [HttpPost]
        [Route("saveMassive")]
        //  [Authorize]
        public IHttpActionResult GenPersonVisit_saveMassive(List<GenPersonVisit> list)
        {
            try
            {
                _generalService.GenPersonVisit_SaveMassive(list);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion



        #region Visitas por Fecha
        [HttpPost]
        [Route("searchByDocAndDate")]
        public IHttpActionResult GenPersonVisit_ByDocAndDate(GenPersonVisitFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _generalService.GenPersonVisit_ByDocAndDate(obj);
                    return Ok(model);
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
