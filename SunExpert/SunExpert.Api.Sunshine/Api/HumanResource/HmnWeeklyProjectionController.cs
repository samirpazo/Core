using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnWeeklyProjection")]
    public class HmnWeeklyProjectionController : BaseApiController
    {
        IHumanResourceService _service;

        public HmnWeeklyProjectionController(IHumanResourceService service)
        {
            _service = service;
        }

        #region Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnWeeklyProjection_Save([FromBody] HmnWeeklyProjection obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        // Asignar auditoria si las propiedades no vienen del front
                        // obj.UsrCreateID = requestID; 
                        obj = _service.HmnWeeklyProjection_Save(obj);
                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Pagination
        [HttpPost]
        [Route("paginate")]
        public IHttpActionResult HmnWeeklyProjection_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                     int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                     if (usrCurrent == requestID)
                     {
                        var result = _service.HmnWeeklyProjection_P(dtr);
                        return Ok(result);
                     }
                     return BadRequest("Credenciales Incorrectas");
                }
                return BadRequest("Datos nulos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region List
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnWeeklyProjection_L(int requestID)
        {
            try
            {
                 int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                 if (usrCurrent == requestID)
                 {
                    var result = _service.HmnWeeklyProjection_L();
                    return Ok(result);
                 }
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