using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/HmnCreationPeriods")]
    [Authorize]
    public class HmnCreationPeriodsController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        private IHttpActionResult status;

        public HmnCreationPeriodsController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnCreationPeriods_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        status = Ok(_humanresourceService.HmnCreationPeriods_P(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciañes Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }
                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnCreationPeriods_Save(HmnCreationPeriods obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_humanresourceService.HmnCreationPeriods_Save(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }


        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnCreationPeriods_L(byte type, int? year, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_humanresourceService.HmnCreationPeriods_L(type, year));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
    }
}
