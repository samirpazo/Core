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
    [RoutePrefix("api/chamberprepacking")]
    public class FrzChamberPrePackingController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzChamberPrePackingController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzChamberPrePacking_Save(FrzChamberPrePacking fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberPrePacking_Save(fas));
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
        public IHttpActionResult FrzChamberPrePacking_List(FrzChamberPrePackingCE fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberPrePacking_List(fas));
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
        [Route("pagination")]
        public IHttpActionResult FrzChamberPrePacking_RPTEX([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzChamberPrePacking_RPTEX(dtr);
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
        [Route("detail")]
        public IHttpActionResult FrzChamberPrePackingDetail_List(FrzChamberPrePackingDetailCE fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberPrePackingDetail_List(fas));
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
        [Route("resumendetail")]
        public IHttpActionResult ResumenDetail_List(FrzChamberPrePackingCE frz, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.ResumenDetail_List(frz));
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
        [Route("agrupar")]
        public IHttpActionResult FrzChamberPrePackingDetail_Agrupar(FrzChamberIncomePalletCE fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberPrePackingDetail_Agrupar(fas));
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
        [Route("getcampaignschamber")]
        public IHttpActionResult FrzChamberPrePacking_GetCampaigns(FrzChamberIncomePalletCE fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberPrePacking_GetCampaigns(fas));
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
        [Route("listpicking")]
        public IHttpActionResult FrzChamberPrePacking_ListPicking(FrzChamberPrePackingCE fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberPrePacking_ListPicking(fas));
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
        [Route("listpickingdispatch")]
        public IHttpActionResult FrzChamberPrePacking_ListPickingDispatch(FrzChamberPrePackingCE fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberPrePacking_ListPickingDispatch(fas));
                }
                else
                    return BadRequest("");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
