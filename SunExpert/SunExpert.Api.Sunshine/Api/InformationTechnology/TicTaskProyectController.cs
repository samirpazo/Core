using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{

    [Authorize]
    [RoutePrefix("api/taskProyect_v1")]
    public class TicTaskProyectController : BaseApiController
    {
        private IInformationTechnologyService _informationTechnologyService;

        public TicTaskProyectController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }


        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TicTaskProyect_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {

                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicTaskProyect_P(obj, requestID);
                        return Ok(model);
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

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TicTaskProyect_Save(TicTaskProyect obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_informationTechnologyService.TicTaskProyect_Save(obj));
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

        #region Personal de TI
        [HttpPost]
        [Route("ticworkers")]
        public IHttpActionResult TicPerson_SearchByArea(TicTaskFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicPerson_SearchByArea(obj);
                        return Ok(model);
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
    }
}