using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/ConfigurationVehicle")]
    public class ConfigurationVehicleController : BaseApiController
    {
        #region Variables
        private ITechnicalAssistanceService _technicalAssistanceService;
        private IHttpActionResult status;
        #endregion

        #region Constructor
        public ConfigurationVehicleController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        #endregion




        #region Config Vehicle - Listar todos los vehiculos tipo camion
        [HttpPost]
        [Route("GetVehicleList")]
        public IHttpActionResult TasConfigurationVehicle_L(string search, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_technicalAssistanceService.TasConfigurationVehicle_L());
                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }


                }
                else { status = BadRequest("Credenciales Incorrectas"); }


                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion


        #region Config Vehicle - Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult ConfigurationVehicle_Save(TasConfigurationVehicle obj, int requestID)
        {

            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (obj != null && usrCurrent == requestID)
                {

                    status = Ok(_technicalAssistanceService.ConfigurationVehicle_Save(obj));
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }


            }
            catch (Exception ex)
            {
                status = BadRequest(ex.GetBaseException().Message);
            }

            return status;

        }
        #endregion



















        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ConfigurationVehicle_Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter da = _technicalAssistanceService.ConfigurationVehicle_P(dtr);
                        return Ok(da);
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
