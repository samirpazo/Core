using System;
using System.Web;
using System.Web.Http;
using SunExpert.Sale.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Sale
{
    [Authorize]
    [RoutePrefix("api/slesaleprogramdetail")]
    public class SleSaleProgramDetailController : BaseApiController
    {
        private ISaleService _saleService;

        public SleSaleProgramDetailController(ISaleService _saleService)
        {
            this._saleService = _saleService;
        }


        [HttpPost]
        [Route("list")]
        public IHttpActionResult SleSaleProgramDetail_L(int SpgID, int requestID)
        {
            try
            {
                if (SpgID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_saleService.SleSaleProgramDetail_L(SpgID));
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
    }
}