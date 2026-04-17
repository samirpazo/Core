using System;
using System.Web;
using System.Web.Http;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{
    [Authorize]
    [RoutePrefix("api/equipmentassignamentdetail")]
    public class TicEquipmentAssignamentDetailController : BaseApiController
    {

        private IInformationTechnologyService _informationTechnologyService;
        private IHttpActionResult status;

        public TicEquipmentAssignamentDetailController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }


        #region Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TicEquipmentAssignamentDetail_Save(TicEquipmentAssignamentDetail obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipmentAssignamentDetail_Save(obj));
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

        #region Paginacion
        [HttpPost]
        [Route("list")]
        public IHttpActionResult TicEquipmentAssignamentDetail_L(TicEquipmentAssignamentDetailFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipmentAssignamentDetail_L(obj));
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

    }
}
