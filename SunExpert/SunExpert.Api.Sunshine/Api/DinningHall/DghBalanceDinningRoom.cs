using System;
using System.Web;
using System.Web.Http;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.DinningHall
{
    [Authorize]
    [RoutePrefix("api/DghBalanceDinningRoom")]
    public class DghBalanceDinningRoomController : BaseApiController
    {
        IDinningHallService _dinningHallService;
        public DghBalanceDinningRoomController() => _dinningHallService = (IDinningHallService)(new DinningHallService());

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult DghBalanceDinningRoom_P([FromBody] DataTableRequest dtr, int requestID)
        {
            if (dtr != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    DataTableAdapter dta = _dinningHallService.DghBalanceDinningRoom_P(dtr);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }
    }
}