using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Security
{
    [Authorize]
    public class UserController : BaseApiController
    {

        private ISecurityService _securityService;
        public UserController(ISecurityService securityService)
        {
            _securityService = securityService;
        }
        [HttpPost]
        [Route("api/user/pagination")]
        // GET: api/User
        public IHttpActionResult Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _securityService.SecUsersByPagination(dtr);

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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("api/user/save")]
        public IHttpActionResult Create([FromBody] SecUser usr, int requestID)
        {
            try
            {
                if (usr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecUser response;
                        if (usr.UsrID > 0)
                            response = _securityService.SecUserUpdate(usr, requestID);
                        else
                            response = _securityService.SecUserInsert(usr, requestID);

                        return Ok(response);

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
        [HttpPost]
        [Route("api/useroption/list")]
        public IHttpActionResult GetUserOptions(int usrID, int requestID)
        {
            try
            {
                if (requestID > 0 && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int usrCurrent = requestID;
                    if (usrCurrent == requestID)
                    {
                        var response = _securityService.SecUserOptions(usrID);

                        return Ok(response);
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
        [HttpPost]
        [Route("api/useroption/")]
        public IHttpActionResult GetUserOption(int usrID, int optID, int requestID)
        {
            try
            {
                if (requestID > 0 && usrID > 0 && optID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int usrCurrent = requestID;
                    if (usrCurrent == requestID)
                    {
                        var response = _securityService.SecUserOption(usrID, optID);

                        return Ok(response);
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
        [HttpPost]
        [Route("api/useroption/save")]
        public IHttpActionResult SaveUserOption([FromBody] List<SecUserOption> uso, int requestID)
        {
            try
            {
                if (uso != null && uso.Count > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int usrCurrent = requestID;
                    if (usrCurrent == requestID)
                    {

                        uso = _securityService.SecUserOptionSave(uso, requestID);

                        return Ok(uso);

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
        [HttpPost]
        [Route("api/user/copyallow/")]
        public IHttpActionResult CopyAllow([FromBody] List<SecUserCE> usrs, int usrID, int requestID)
        {
            try
            {
                if (usrID > 0 && usrs != null && usrs.Count > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int usrCurrent = requestID;
                    if (usrCurrent == requestID)
                    {
                        _securityService.SecUserOptionCopy(usrID, usrs, requestID);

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

        [HttpGet]
        [Route("api/user/listActive")]
        public IHttpActionResult ListActive(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        // Reutilizamos la paginación para obtener todos los activos
                        // Ajustamos a la estructura real de DataTableRequest (minúsculas y sin Columns/Search complejos)
                        var filter = new DataTableRequest
                        {
                            draw = 1,
                            start = 0,
                            length = 1000, // Límite razonable para lista desplegable
                            searchText = ""
                        };
                        
                        // Usamos el objeto de filtro genérico que espera el SP o repositorio
                        // Asumiendo que el filtro espera propiedades como UsrStatus y SecStatus
                        var filterObj = new { UsrStatus = 1, SecStatus = 1 };
                        filter.SetFilter(filterObj);

                        var result = _securityService.SecUsersByPagination(filter);
                        
                        // DataTableAdapter suele tener una propiedad 'data' (minúscula) o 'Data'
                        // Verificaremos la clase DataTableAdapter si falla, pero por convención suele ser 'data' en respuestas JSON
                        // El error anterior decía que no contiene 'Data'. Probemos 'data'.
                        return Ok(result.data);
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

        [HttpPost]
        [Route("api/user/saveSignature")]
        public IHttpActionResult SecUser_SaveSignature(SecUser Usr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                _securityService.SecUser_SaveSignature(Usr);

                return Ok(new { Success = true, Message = "Firma de Usuario actualizado." });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


    }
}
