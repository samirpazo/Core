using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/ListTreatment")]
    public class ListTreatmentController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;
        #endregion

        #region #region Contructor
        public ListTreatmentController(IFreshProductionService _freshproductionService)
        {
            this._freshproductionService = _freshproductionService;
        }
        #endregion

        #region  Pagination
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ListTreatment_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.ListTreatment_P(dtr);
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

        #region treatement save

        [HttpPost]
        [Route("save")]
        public IHttpActionResult save([FromBody] PrfTreatmentFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshproductionService.ListTreatment_U(obj));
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
    }
}