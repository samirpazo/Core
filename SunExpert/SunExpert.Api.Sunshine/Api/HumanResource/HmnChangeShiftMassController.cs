using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Logger;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/HmnChangeShiftMass")]
    [Authorize]
    public class HmnChangeShiftMassController : BaseApiController
    {
        private readonly IHumanResourceService _humanresourceService;

        public HmnChangeShiftMassController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnChangeShiftMass_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    DataTableAdapter dta = _humanresourceService.HmnChangeShiftMass_P(dtr);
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

        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnChangeShiftMass_S(HmnChangeShiftMassCE dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _humanresourceService.HmnChangeShiftMass_S(dtr);
                    return Ok();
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