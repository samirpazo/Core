
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{

    [Authorize]
    [RoutePrefix("api/FrzChamberPalletLosses")]
    public class FrzChamberPalletLossesController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzChamberPalletLossesController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzChamberPalletLosses_L(FrzChamberPalletLossesCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzChamberPalletLosses_L(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzChamberPalletLosses_I(List<FrzChamberIncomePalletDetailCE> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberPalletLosses_I(obj));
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
        [Route("pagination")]
        public IHttpActionResult FrzChamberPalletLosses_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzChamberPalletLosses_P(dtr);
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
        [Route("listPalletGroupID")]
        public IHttpActionResult FrzIncomePalletAreaChamber_L(FrzChamberPalletLossesCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzIncomePalletAreaChamber_L(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }



    }
}