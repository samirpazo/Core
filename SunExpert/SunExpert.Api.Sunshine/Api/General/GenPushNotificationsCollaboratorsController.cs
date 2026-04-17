using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/GenPushNotificationsCollaborators")]
    public class GenPushNotificationsCollaboratorsController : BaseApiController
    {
        IGeneralService _generalService;
        public GenPushNotificationsCollaboratorsController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("Save")]
        public IHttpActionResult GenPushNotificationsCollaborator_S([FromBody] GenPushNotificationsCollaborator obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_generalService.GenPushNotificationsCollaborator_S(obj));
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


        [HttpPost]
        [Route("GetByDNI")]
        public IHttpActionResult GenPushNotificationsCollaborator_ByDNI([FromBody] string ColDNI, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_generalService.GenPushNotificationsCollaborator_ByDNI(ColDNI));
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


    }
}