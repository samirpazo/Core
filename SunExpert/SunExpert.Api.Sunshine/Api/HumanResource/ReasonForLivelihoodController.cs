using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/reasonforlivelihood")]
    [Authorize]
    public class ReasonForLivelihoodController : BaseApiController
    {
        private readonly IHumanResourceService _humanresourceService;

        public ReasonForLivelihoodController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult Save([FromBody] HmnReasonForLivelihood obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        _humanresourceService.HmnReasonForLivelihood_S(obj);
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

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    //  HmnAccessSchedulingCE filter = dtr.GetFilter<HmnAccessRestrictionCE>();
                    DataTableAdapter dta = _humanresourceService.HmnReasonForLivelihood_P(dtr);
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
        [Route("list")]
        public IHttpActionResult List([FromBody] byte typeAdmonition, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    //  HmnAccessSchedulingCE filter = dtr.GetFilter<HmnAccessRestrictionCE>();
                    var dta = _humanresourceService.HmnReasonForLivelihood_L(typeAdmonition);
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