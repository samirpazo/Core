using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/TransportCoste")]
    public class TasTransportCosteController : BaseApiController
    {
        #region Variables

        private IHttpActionResult status;
        private ITechnicalAssistanceService _technicalAssistanceService;

        #endregion

        #region Constructor
        public TasTransportCosteController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        #endregion

        #region Transport Config Coste 

        #region Transport Config Coste - Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasTransportConfigCoste_Save(TasTransportCoste obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasTransportConfigCoste_Save(obj));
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

        #region Transport Config Coste - Paginated
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasTransportConfigCoste_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasTransportConfigCoste_P(dtr);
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

        #endregion
    }
}