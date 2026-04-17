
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
    [RoutePrefix("api/processsampling")]
    public class FrzProcessSamplingController : BaseApiController
    {
        private readonly IFrozenProductionService _frozenProductionService;

        public FrzProcessSamplingController(IFrozenProductionService frozenProductionService)
        {
            _frozenProductionService = frozenProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzProcessSampling_Save(FrzProcessSampling obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzProcessSampling_Save(obj));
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
        [Route("list")]
        public IHttpActionResult FrzProcessSampling_L(FrzProcessSamplingCE obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnLinesProcessSampling_L(obj));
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
        public IHttpActionResult FrzCtnProcessSampling_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzCtnProcessSampling_P(dtr);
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


        /*[HttpPost]
        [Route("byId")]
        public IHttpActionResult FrzProcessSamplingById_S(FrzProcessSamplingCE obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzProcessSamplingById_S(obj));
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
        }*/


        [HttpPost]
        [Route("lst")]
        public IHttpActionResult FrzCtnLinesProcessSampling_List(FrzProcessSamplingCE obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnLinesProcessSampling_List(obj));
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
        [Route("listdetail")]
        public IHttpActionResult FrzProcessSamplingDetail_L_ByID(FrzProcessSamplingDetailCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzProcessSamplingDetail_L_ByID(obj));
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
        [Route("listPeriod")]
        public IHttpActionResult FrzCtnProcessSampling_ListPeriod(FrzProcessSamplingCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnProcessSampling_ListPeriod(obj));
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