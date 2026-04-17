using System;
using System.Web.Http;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{

    [Authorize]
    [RoutePrefix("api/driverengagement")]
    public class TasDriverEngagementController : BaseApiController
    {

        private ITechnicalAssistanceService _technicalAssistanceService;

        public TasDriverEngagementController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }


        [HttpPost]
        [Route("persons")]
        public IHttpActionResult TasDriverEngagement_P([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    GenPerson obj = dtr.GetFilter<GenPerson>();
                    DataTableAdapter dta = _technicalAssistanceService.TasDriverEngagement_P(dtr, obj.TypePerson, obj.SecStatus);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");


            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }


    }
}
