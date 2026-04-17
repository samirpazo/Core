using System;
using System.Web;
using System.Web.Http;
using SunExpert.HelpDesk.Domain.Entity;
using SunExpert.HelpDesk.Domain.Filter;
using SunExpert.HelpDesk.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HelpDesk
{
    [Authorize]
    [RoutePrefix("api/ticket")]
    public class HdkTicketController : BaseApiController
    {
        private IHelpDeskService _helpDeskService;

        public HdkTicketController(IHelpDeskService helpDeskService)
        {
            _helpDeskService = helpDeskService;
        }

        #region Listar
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HdkTicket_L(HdkTicketFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _helpDeskService.HdkTicket_List(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HdkTicket_Save(HdkTicket obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_helpDeskService.HdkTicket_Save(obj));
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
        #endregion

        #region Guardar
        [HttpPost]
        [Route("liststate")]
        public IHttpActionResult HdkStageKamba_List(HdkTicketFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_helpDeskService.HdkStageKamba_List(obj));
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
        #endregion

    }
}
