using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.__Module__.Domain.Entity;
using SunExpert.__Module__.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.__Module__
{
    [Authorize]
    [RoutePrefix("api/__Prefix____Entity__")]
    public class __Prefix____Entity__Controller : BaseApiController
    {
        I__Module__Service _service;

        public __Prefix____Entity__Controller(I__Module__Service service)
        {
            _service = service;
        }

        #region Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult __Prefix____Entity___Save([FromBody] __Prefix____Entity__ obj, int requestID)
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
                        obj = _service.__Prefix____Entity___Save(obj);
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
        public IHttpActionResult __Prefix____Entity___P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                     int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                     if (usrCurrent == requestID)
                     {
                        var result = _service.__Prefix____Entity___P(dtr);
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
        public IHttpActionResult __Prefix____Entity___L(int requestID)
        {
            try
            {
                 int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                 if (usrCurrent == requestID)
                 {
                    var result = _service.__Prefix____Entity___L();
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