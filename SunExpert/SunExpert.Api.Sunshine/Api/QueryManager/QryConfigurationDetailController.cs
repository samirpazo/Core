using System;
using System.Web;
using System.Web.Http;
using SunExpert.QueryManager.Domain.Customize;
using SunExpert.QueryManager.Domain.Entity;
using SunExpert.QueryManager.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.QueryManager
{
    [Authorize]
    [RoutePrefix("api/qryconfigurationdetail")]
    public class QryConfigurationDetailController : BaseApiController
    {
        private IQueryManagerService _queryManagerService;

        public QryConfigurationDetailController(IQueryManagerService _queryManagerService)
        {
            this._queryManagerService = _queryManagerService;
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult QryConfigurationDetail_Save(QryConfigurationDetail obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryConfigurationDetail_Save(obj));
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
        public IHttpActionResult QryConfigurationDetail_L(QryConfigurationDetailCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryConfigurationDetail_L(obj));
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