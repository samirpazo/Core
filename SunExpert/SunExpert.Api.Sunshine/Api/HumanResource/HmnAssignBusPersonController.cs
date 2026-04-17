using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/hmnassignbusperson")]
    [Authorize]
    public class HmnAssignBusPersonController : BaseApiController
    {
        private readonly IHumanResourceService _humanresourceService;

        public HmnAssignBusPersonController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult Save([FromBody] HmnAssignBusPerson obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        _humanresourceService.HmnAssignBusPerson_Save(obj);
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
                    DataTableAdapter dta = _humanresourceService.HmnAssignBusPerson_P(dtr);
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
        [Route("exporttoexcel")]
        public IHttpActionResult ExportToExcel([FromBody] HmnAssignBusPerson obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        List<HmnAssignBusPersonCE> list = _humanresourceService.HmnAssignBusPerson_ExportToExcel(obj);
                        return Ok(list);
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