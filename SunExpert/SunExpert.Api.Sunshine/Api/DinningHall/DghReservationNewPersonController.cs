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
    [RoutePrefix("api/DghReservationNewPerson")]
    public class DghReservationNewPersonController : BaseApiController
    {
        IDinningHallService _dinningHallService;
        public DghReservationNewPersonController() => _dinningHallService = (IDinningHallService)(new DinningHallService());

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult DghReservationNewPerson_P([FromBody] DataTableRequest dtr, int requestID)
        {
            if (dtr != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    DataTableAdapter dta = _dinningHallService.DghReservationNewPerson_P(dtr);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult DghReservationNewPerson_S(DghReservationNewPerson obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _dinningHallService.DghReservationNewPerson_S(obj);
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
        [Route("list")]
        public IHttpActionResult DghReservationNewPerson_L(int RequestID)
        {
            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
            if (usrCurrent == RequestID)
            {
                var dta = _dinningHallService.DghReservationNewPerson_L();
                return Ok(dta);
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }
    }
}