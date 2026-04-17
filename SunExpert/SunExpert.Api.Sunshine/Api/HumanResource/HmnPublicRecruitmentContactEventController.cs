using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnPublicRecruitmentContactEvent")]
    public class HmnPublicRecruitmentContactEventController : BaseApiController
    {
        IHumanResourceService _service;

        public HmnPublicRecruitmentContactEventController(IHumanResourceService service)
        {
            _service = service;
        }

        #region Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnPublicRecruitmentContactEvent_Save([FromBody] HmnPublicRecruitmentContactEvent obj, int requestID)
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
                        obj = _service.HmnPublicRecruitmentContactEvent_Save(obj);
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
        public IHttpActionResult HmnPublicRecruitmentContactEvent_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                     int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                     if (usrCurrent == requestID)
                     {
                        var result = _service.HmnPublicRecruitmentContactEvent_P(dtr);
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
        public IHttpActionResult HmnPublicRecruitmentContactEvent_L(int requestID)
        {
            try
            {
                 int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                 if (usrCurrent == requestID)
                 {
                    var result = _service.HmnPublicRecruitmentContactEvent_L();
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