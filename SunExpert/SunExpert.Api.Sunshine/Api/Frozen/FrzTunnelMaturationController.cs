
using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FrozenProduction
{
    [Authorize]
    [RoutePrefix("api/FrzMaturationTunnel")]
    public class FrzTunnelMaturationController : BaseApiController
    {
        #region Variables
        private IFrozenProductionService _frozenProductionService;
        #endregion

        #region Constructor

        public FrzTunnelMaturationController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        #endregion


        #region Paginado
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzMadurationTunnel_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzMadurationTunnel_P(dtr);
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

        #endregion

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzMadurationTunnel_Save(FrzTunnelMaduration obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMadurationTunnel_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #endregion


        #region Listar todos los tuneles

        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzTunnelMaduration_L(FrzTunnelMaturationFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzTunnelMaturation_L(obj));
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

        #endregion

        #region Listar todos las camaras

        [HttpPost]
        [Route("listChamber")]
        public IHttpActionResult FrzChamberMaduration_L(FrzTunnelMaturationFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzChamberMaduration_L(obj));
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

        #endregion

        #region Listar todos las californianos

        [HttpPost]
        [Route("listCalifornian")]
        public IHttpActionResult FrzCalifornianMaduration_L(FrzTunnelMaturationFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzCalifornianMaduration_L(obj));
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

        #endregion

        #region Listar todos las ambientes

        [HttpPost]
        [Route("listEnvironment")]
        public IHttpActionResult FrzEnvironmentMaduration_L(FrzTunnelMaturationFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzEnvironmentMaduration_L(obj));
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

        #endregion


    }

}