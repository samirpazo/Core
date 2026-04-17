
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/activityArea")]
    public class ActivityAreaController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public ActivityAreaController(IFreshProductionService __freshProductionService)
        {
            this._freshProductionService = __freshProductionService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ActivityAreaControllerPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _freshProductionService.ActivityArea_P(dtr);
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
        public IHttpActionResult ActivityArea_Save(PrfActivityArea obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.ActivityArea_Save(obj);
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
        public IHttpActionResult ActivityArea_List(int RequestID, byte TypeShip, int typearea)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    List<PrfActivityAreaCE> dta = _freshProductionService.ActivityArea_List(TypeShip, typearea);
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