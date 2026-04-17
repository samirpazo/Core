using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{
    [Authorize]
    [RoutePrefix("api/TicEquipmentCharacteristic")]
    public class TicEquipmentCharacteristicController : BaseApiController
    {

        private IInformationTechnologyService _informationTechnologyService;
        private IHttpActionResult status;

        public TicEquipmentCharacteristicController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }


        #region Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TicEquipmentCharacteristic_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipmentCharacteristic_P(obj));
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
        public IHttpActionResult TicEquipmentCharacteristic_Save(TicEquipmentCharacteristic obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipmentCharacteristic_Save(obj));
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
