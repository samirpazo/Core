using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/GenUbigee")]
    public class GenUbigeeController : BaseApiController
    {

        private ITechnicalAssistanceService _technicalAssistanceService;
        // GET: TasHarvestSchedule
        public GenUbigeeController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        [HttpPost]
        [Route("listUbigee")]
        public IHttpActionResult Ubigee_List(string Search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasGenUbigeeCE> dta = _technicalAssistanceService.GenUbigee_List(Search);
                    return Ok(dta);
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
