using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{
    [Authorize]
    [RoutePrefix("api/brandcomponent")]
    public class TicBrandComponentController : BaseApiController
    {

        private IInformationTechnologyService _informationTechnologyService;
        private IHttpActionResult status;

        public TicBrandComponentController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }


        #region Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TicBrandComponent_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicBrandComponent_P(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciañes Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }
                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion


        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TicBrandComponent_Save(TicBrandComponent obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicBrandComponent_Save(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        #region Listar y buscar
        [HttpPost]
        [Route("list")]
        public IHttpActionResult TicBrandComponent_L(TicBrandComponentFilter fil, int requestID)
        {

            try
            {
                if (fil != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicBrandComponent_L(fil));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

    }
}
