using SunExpert.Api.Sunshine.Api.HumanResource.HumanResourceRequest;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
using System;
using System.Data;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    public class HmnHolidayController : BaseApiController
    {

        IHumanResourceService _humanresourceService;
        public HmnHolidayController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("api/humanresource/HmnHoliday/pagination")]
        public IHttpActionResult HmnHoliday_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _humanresourceService.HmnHoliday_P(dtr);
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
        [Route("api/humanresource/HmnHoliday/save")]
        public IHttpActionResult HmnHoliday_S(HmnHoliday obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _humanresourceService.HmnHoliday_S(obj);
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

        [HttpPost]
        [Route("api/humanresource/HmnHoliday/assign")]
        public IHttpActionResult HmnHoliday_assign(AssignHolidayMass assignHoliday, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Id", typeof(int));

                    foreach (int id in assignHoliday.workers)
                    {
                        dt.Rows.Add(id);
                    }
                    DataTable table = _humanresourceService.HmnHoliday_assign(dt,assignHoliday.HolidayDate,assignHoliday.HourQuantity, requestID);
                    return Ok(table); 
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
