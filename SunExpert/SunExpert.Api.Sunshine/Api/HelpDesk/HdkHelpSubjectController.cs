using System;
using System.Web;
using System.Web.Http;
using SunExpert.HelpDesk.Domain.Entity;
using SunExpert.HelpDesk.Domain.Filter;
using SunExpert.HelpDesk.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.HelpDesk
{
    [Authorize]
    [RoutePrefix("api/helpsubject")]
    public class HdkHelpSubjectController : BaseApiController
    {
        private IHelpDeskService _helpDeskService;

        public HdkHelpSubjectController(IHelpDeskService helpDeskService)
        {
            _helpDeskService = helpDeskService;
        }

        #region Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HdkHelpSubject_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _helpDeskService.HdkHelpSubject_P(obj);
                        return Ok(model);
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

        #region Listar
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HdkHelpSubject_L(HdkHelpSubjectFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _helpDeskService.HdkHelpSubject_List(obj);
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
        public IHttpActionResult HdkHelpSubject_Save(HdkHelpSubject obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_helpDeskService.HdkHelpSubject_Save(obj));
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
