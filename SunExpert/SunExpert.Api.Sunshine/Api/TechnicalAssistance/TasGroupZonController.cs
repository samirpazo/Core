using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/TasGroupZon")]
    public class TasGroupZonController : BaseApiController
    {

        #region Variables
        private IHttpActionResult status;
        private ITechnicalAssistanceService _technicalAssistanceService;
        #endregion

        #region #region Contructor
        public TasGroupZonController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        #endregion



        #region Group Zon - Pagination
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasGroupZon_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasGroupZon_P(dtr);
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

        #region Group Zon - Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult Save([FromBody] TasGroupZon obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_technicalAssistanceService.TasGroupZon_I(obj));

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


        [HttpPost]
        [Route("GetZonesByGroup")]
        public IHttpActionResult TasGroupZon_L([FromBody] TasGroupZonCE flt, int requestID)
        {
            try
            {

                if (flt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_technicalAssistanceService.TasGroupZon_L(flt));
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
    }
}