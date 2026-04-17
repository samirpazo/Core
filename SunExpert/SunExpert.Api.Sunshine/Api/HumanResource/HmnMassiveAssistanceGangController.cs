using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Web;
using System.Web.Http;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/HmnMassiveAssistanceGang")]
    [Authorize]
    public class HmnMassiveAssistanceGangController : BaseApiController
    {
        private readonly IHumanResourceService _humanresourceService;

        public HmnMassiveAssistanceGangController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnMassiveAssistanceGang_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    DataTableAdapter dta = _humanresourceService.HmnMassiveAssistanceGang_P(dtr);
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
        public IHttpActionResult HmnMassiveAssistanceGang_S(List<HmnMarking> obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<HmnMarking> dta = _humanresourceService.HmnMassiveAssistanceGang_S(obj);
                        return Ok(dta);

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

        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnMassiveAssistanceGang_L(HmnMassiveAssistanceGangCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _humanresourceService.HmnMassiveAssistanceGang_L(obj);
                        return Ok(dta);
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