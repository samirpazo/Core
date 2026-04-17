using SunExpert.Helper.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using SunExpert.General.ServiceInterface;
using SunExpert.General.Domain.Entity;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/parameterpermissionuser")]
    public class GenParameterPermissionUserController : BaseApiController
    {
        IGeneralService _generalService;
        public GenParameterPermissionUserController(IGeneralService generalService, IGenParameterSystemService parameterService) : base(parameterService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult ParameterPermissionUser_Save(GenParameterPermissionUser obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_generalService.ParameterPermissionUser_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult ParameterPermissionUser_L(GenParameterPermissionUser obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_generalService.ParameterPermissionUser_L(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}