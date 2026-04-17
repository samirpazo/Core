using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/PrfCreatePalletTempMirror")]
    public class PrfCreatePalletTempMirrorController : BaseApiController
    {
        private readonly IFreshProductionService _freshProductionService;

        public PrfCreatePalletTempMirrorController(IFreshProductionService freshProductionService)
        {
            this._freshProductionService = freshProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfCreatePalletTempMirror(PrfCreatePalletTempMirrorAllCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    //obj.UsrCreateID = requestID;
                    var po = obj.PalletsOne;
                    var poTwo = obj.PalletsTwo;
                    for (int i = 0; i < po.Count; i++)
                    {
                        _freshProductionService.prfCreatePalletTempMirror_S(new PrfFsmaChange
                        {
                            LlpID = po[i].LlpID,
                            LlpIDm = poTwo[i].LlpID,
                            UsrCreateID = usrCurrent,
                            FsAction = obj.FsAction
                        });

                    }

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
        public IHttpActionResult PrfCreatePalletTempMirrorList(PrfCreatePalletTempMirrorListCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    //obj.UsrCreateID = requestID;



                    return Ok(_freshProductionService.PrfCreatePalletTempMirrorList(obj));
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