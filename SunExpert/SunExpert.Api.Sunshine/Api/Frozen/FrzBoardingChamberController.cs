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
    [RoutePrefix("api/boardingChamber")]
    public class FrzBoardingChamberController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzBoardingChamberController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzBoardingChamber_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzBoardingChamber_P(dtr);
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
        [Route("save")]
        public IHttpActionResult FrzBoardingChamber_Save([FromBody] FrzBoardingChamber obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzBoardingChamber_Save(obj));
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
        [Route("listpalletoutput")]
        public IHttpActionResult FrzBoardingChamber_ListPalletOutput(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzBoardingChamber_ListPalletOutput());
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
        [Route("search")]
        public IHttpActionResult FrzBoardingChamber_Search(int ExpID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzBoardingChamber_Search(ExpID));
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
        [Route("listchamber")]
        public IHttpActionResult FrzBoardingChamber_ListChamber(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzBoardingChamber_ListChamber());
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
        [Route("list")]
        public IHttpActionResult FrzBoardingChamber_L(FrzBoardingChamberCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzBoardingChamber_L(obj));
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
        [Route("listmovimients")]
        public IHttpActionResult FrzBoardingChamber_PalletMovimientsList(FrzBoardingChamberCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzBoardingChamber_PalletMovimientsList(obj));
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