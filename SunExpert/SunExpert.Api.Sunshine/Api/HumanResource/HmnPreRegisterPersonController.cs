using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    public class HmnPreRegisterPersonController : BaseApiController
    {
        // GET: HmnPreRegistrationPerson

        IHumanResourceService _humanresourceService;
        public HmnPreRegisterPersonController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("api/humanresource/preregister/save")]
        public IHttpActionResult HmnPreRegisterPerson_S([FromBody] HmnPreRegisterPerson obj)
        {
            try
            {
                if (obj != null)
                {
                    return Ok(_humanresourceService.HmnPreRegisterPerson_S(obj));

                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("api/humanresource/preregister/pagination")]
        public IHttpActionResult HmnPreRegisterPerson_P(DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _humanresourceService.HmnPreRegisterPerson_P(dtr);
                        return Ok(dta);
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

    }
}