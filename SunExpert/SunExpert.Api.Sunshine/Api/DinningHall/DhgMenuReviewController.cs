using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Web;
using System.Web.Http;


namespace SunExpert.Api.Sunshine.Api.DinningHall
{
    [RoutePrefix("api/DhgMenuReview")]
    [Authorize]
    public class DhgMenuReviewController : BaseApiController
    {
        IDinningHallService _generalService;

        private IHttpActionResult status;

        // GET: Definition
        public DhgMenuReviewController() => _generalService = (IDinningHallService)(new DinningHallService());

        [HttpPost]
        [Route("save")]
        public IHttpActionResult DhgMenuReview_Save(DhgMenuReview obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_generalService.DhgMenuReview_Save(obj));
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
