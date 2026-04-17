using System;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/campaign")]
    public class CampaignController : BaseApiController
    {
        // GET: Campaign
        IGeneralService _generalService;
        public CampaignController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult GenCampaignByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenCampaignByPagination(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }

        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult Save([FromBody] GenCampaign cmp, int requestID)
        {
            try
            {
                if (cmp != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (cmp.CmpID > 0)
                            cmp = _generalService.GenCampaignUpdate(cmp, requestID);
                        else
                            cmp = _generalService.GenCampaignInsert(cmp, requestID);

                        return Ok(cmp);

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
    }
}