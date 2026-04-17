using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/hmnBiometricEquipment")]
    public class HmnBiometricEquipmentController : BaseApiController
    {
        private IHumanResourceService _humanresourceService;

        public HmnBiometricEquipmentController(IHumanResourceService _humanresourceService)
        {
            this._humanresourceService = _humanresourceService;
        }

        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnBiometricEquipment_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _humanresourceService.HmnBiometricEquipment_P(obj);
                        return Ok(model);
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
        #endregion

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnBiometricEquipment_Save(HmnBiometricEquipment obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_humanresourceService.HmnBiometricEquipment_Save(obj));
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

        #region Listar
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnBiometricEquipment_L()
        {
            try
            {
                var dta = _humanresourceService.HmnBiometricEquipment_L();
                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #region isConnected
        [HttpPost]
        [Route("isConnected")]
        public IHttpActionResult HmnBiometricEquipment_UrsConnect(int requestID)
        {
            try
            {
                var dta = _humanresourceService.HmnBiometricEquipment_UrsConnect(requestID);
                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion


    }
}
