using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.ServiceInterface;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.SupplyChain
{
    [Authorize]
    [RoutePrefix("api/SpcDocument")]
    public class SpcDocumentController : BaseApiController
    {
        private ISupplyChainService _supplyChainService;

        public SpcDocumentController(ISupplyChainService supplyChainService)
        {
            _supplyChainService = supplyChainService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult SpcDocument_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _supplyChainService.SpcDocument_P(dtr);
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
        [Route("list")]
        public IHttpActionResult SpcDocument_L(int SpcID, int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    var dta = _supplyChainService.SpcDocument_L(SpcID);
                    return Ok(dta);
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
        [Route("save")]
        public IHttpActionResult SpcDocument_S(SpcDocument obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _supplyChainService.SpcDocument_S(obj);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}