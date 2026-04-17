using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/certificationrequirement")]
    public class CertificationRequirementController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public CertificationRequirementController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }


        [HttpPost]
        [Route("list")]
        public IHttpActionResult TasCertificationRequirement_List(int CsID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasCertificationRequirementCE> dta = _technicalAssistanceService.TasCertificationRequirement_List(CsID);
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