using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/boardingschedule")]
    public class BoardingScheduleController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;
        public BoardingScheduleController(IFreshProductionService __freshProductionService)
        {
            this._freshProductionService = __freshProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult SlsBoarginSchedule_P(DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshProductionService.SlsBoardingSchedule_P(dtr);
                        return Ok(dta);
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

                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult SlsBoarginSchedule_S(SlsBoardingSchedule obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_freshProductionService.SlsBoardingSchedule_S(obj));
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

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("listSaleOrder")]
        public IHttpActionResult SlsBoarningScheduleSaleOrder_List(string SaleOrder, int requestID, object sap)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    sap = _freshProductionService.SlsBoarningScheduleSaleOrder_List(SaleOrder);
                    return Ok(sap);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception EX)
            {
                return BadRequest(EX.Message);
            }
        }

        [HttpPost]
        [Route("listBosOV")]
        public IHttpActionResult SlsBoarningScheduleDetail_List(int RequestID, int BosID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    List<SlsBoarningScheduleDetailCE> dta = _freshProductionService.SlsBoarningScheduleDetail_List(BosID);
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
    }
}