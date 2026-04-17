using System;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain.Entity;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/gencampaignarea")]
    public class GenCampaignAreaController : BaseApiController
    {
        IGeneralService _generalService;
        #region Variables
        private IHttpActionResult status;
        #endregion

        public GenCampaignAreaController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        #region Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult GenCampaignArea_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenCampaignArea_P(dtr);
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
        #endregion

        #region Guardar
        [HttpPost]
        [Route("Save")]
        public IHttpActionResult GenCampaignArea_Save([FromBody] GenCampaignArea obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_generalService.GenCampaignArea_Save(obj));

                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }

                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

    }
}
