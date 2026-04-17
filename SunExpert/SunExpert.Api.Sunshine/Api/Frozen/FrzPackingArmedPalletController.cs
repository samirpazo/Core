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
    [RoutePrefix("api/packingarmedpallet")]
    public class FrzPackingArmedPalletController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzPackingArmedPalletController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzPackingArmedPallet_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzPackingArmedPallet_P(dtr);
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
        public IHttpActionResult FrzPackingArmedPallet_Save(FrzPackingArmedPallet fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingArmedPallet_Save(fas));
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
        [Route("list")]
        public IHttpActionResult FrzPackingArmedPallet_List(FrzPackingArmedPalletCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzPackingArmedPallet_List(dtr));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("ListDetailPallet")]
        public IHttpActionResult FrzPackingArmedPalletDetail_LD(FrzPackingArmedPalletCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzPackingArmedPalletDetail_LD(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("GetQr")]
        public IHttpActionResult FrzPackingArmedPallet_GetQr(FrzPackingArmedPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingArmedPallet_GetQr(obj));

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
        [Route("getPalletSend")]
        public IHttpActionResult FrzPackingArmedPallet_Send_GetQr(FrzPackingArmedPalletCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzPackingArmedPallet_Send_GetQr(obj));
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
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }


        [HttpPost]
        [Route("createPalletChamber")]
        public IHttpActionResult FrzPackingArmedPallet_G(FrzPackingArmedPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingArmedPallet_G(obj));
                }
                else
                {

                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("generateCod")]
        public IHttpActionResult FrzPackingArmedPallet_CodeGroupPallet(FrzPackingArmedPalletCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzPackingArmedPallet_CodeGroupPallet(obj));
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
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("getcampaignarea")]
        public IHttpActionResult FrzPackingArmedPallet_getCampaignArea(FrzPackingArmedPalletCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzPackingArmedPallet_getCampaignArea(obj));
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
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }



    }

}
