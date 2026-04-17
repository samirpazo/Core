using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/assemblybigbox")]
    public class FrzAssemblyBigBoxController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzAssemblyBigBoxController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzAssemblyBigBox_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzAssemblyBigBox_P(dtr);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzAssemblyBigBox_Save(FrzAssemblyBigBox fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzAssemblyBigBox_Save(fas));
                }
                else
                    return BadRequest("");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("getitem")]
        public IHttpActionResult get([FromBody] FrzAssemblyBigBox fas, int requestID)
        {
            try
            {
                FrzAssemblyBigBoxCE frz = new FrzAssemblyBigBoxCE();
                if (fas != null && requestID > 0)
                {
                    if (fas.AbbID > 0)
                    {
                        int usrcurrent = base.GetCurrentUserId(HttpContext.Current);
                        if (usrcurrent == requestID)
                        {
                            frz = _frozenProductionService.getFrzAssemblyBigBox(fas);
                            return Ok(frz);
                        }
                        else
                            return BadRequest("Credenciales Incorrectas");
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
    }
}
