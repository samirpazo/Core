using System;
using System.Web;
using System.Web.Http;
using SunExpert.InformationTechnology.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{
    [Authorize]
    [RoutePrefix("api/ticproject")]
    public class TicProjectController : BaseApiController
    {
        private IInformationTechnologyService _informationTechnologyService;

        public TicProjectController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }

        #region Listar todos los proyectos
        [HttpPost]
        [Route("list")]
        public IHttpActionResult TicProject_List(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicProject_List();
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
