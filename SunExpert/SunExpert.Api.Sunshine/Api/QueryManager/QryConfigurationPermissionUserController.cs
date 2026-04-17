using System;
using System.Web;
using System.Web.Http;
using SunExpert.QueryManager.Domain.Customize;
using SunExpert.QueryManager.Domain.Entity;
using SunExpert.QueryManager.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.QueryManager
{
    [Authorize]
    [RoutePrefix("api/qryconfigurationpermissionuser")]
    public class QryConfigurationPermissionUserController : BaseApiController
    {
        private IQueryManagerService _queryManagerService;

        public QryConfigurationPermissionUserController(IQueryManagerService _queryManagerService)
        {
            this._queryManagerService = _queryManagerService;
        }

        #region Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult QryConfigurationPermissionUser_Save(QryConfigurationPermissionUser obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryConfigurationPermissionUser_Save(obj));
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


        #region Listar permisos por usuario
        [HttpPost]
        [Route("list")]
        public IHttpActionResult QryConfigurationPermissionUser_List(QryConfigurationPermissionUserCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryConfigurationPermissionUser_List(obj));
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
