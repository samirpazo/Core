using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{

    [Authorize]
    [RoutePrefix("api/AssignLicenseVehicle")]
    public class AssignLicenseVehicleController : BaseApiController
    {

        #region Variables

        private IHttpActionResult status;
        private ITechnicalAssistanceService _technicalAssistanceService;

        #endregion

        #region Constructor
        public AssignLicenseVehicleController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        #endregion

        #region Assign License Vehicle - Paginated
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasAssignLicenseVehicle_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasAssignLicenseVehicle_P(dtr);
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }

            return status;
        }
        #endregion

        #region Assign License Vehicle - Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasAssignLicenseVehicle_Save(TasAssignLicenseVehicle obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasAssignLicenseVehicle_Save(obj));
                }
                else
                    status = BadRequest("Credenciales Incorrectas");

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #endregion
    }
}