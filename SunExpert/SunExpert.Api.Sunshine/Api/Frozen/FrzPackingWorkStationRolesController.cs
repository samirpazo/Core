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
    [RoutePrefix("api/FrzPackingWorkStationRoles")]
    public class FrzPackingWorkStationRolesController : BaseApiController
    {
        private readonly IFrozenProductionService _frozenProductionService;

        public FrzPackingWorkStationRolesController(IFrozenProductionService frozenProductionService)
        {
            _frozenProductionService = frozenProductionService;
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzPackingWorkStationRoles_Save(FrzPackingWorkStationRoles obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingWorkStationRoles_Save(obj));
                }
                else
                {
                    return BadRequest("credenciales incorrectas");
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("listDetailRol")]
        public IHttpActionResult FrzPackingWorkStationRoles_L(FrzPackingWorkStationRolesDetailCE obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingWorkStationRoles_L(obj));
                }
                else
                {
                    return BadRequest("credenciales incorrectas");
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzPackingWorkStationRoles_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzPackingWorkStationRoles_P(dtr);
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
    }
}