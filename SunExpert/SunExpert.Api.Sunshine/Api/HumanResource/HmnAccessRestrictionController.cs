using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/humanresource/AccessRestriction")]
    [Authorize]
    public class HmnAccessRestrictionController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnAccessRestrictionController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    //  HmnAccessSchedulingCE filter = dtr.GetFilter<HmnAccessRestrictionCE>();
                    DataTableAdapter dta = _humanresourceService.HmnAccessRestriction_P(dtr);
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
        public IHttpActionResult Create([FromBody] HmnAccessRestriction adm, int requestID)
        {
            try
            {
                if (adm != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _humanresourceService.HmnAccessRestriction_Save(adm);
                        return Ok();

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}