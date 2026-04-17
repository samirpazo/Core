
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/Turn")]
    public class TurnController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public TurnController(IFreshProductionService __freshProductionService)
        {
            this._freshProductionService = __freshProductionService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfTurnControllerPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _freshProductionService.PrfTurn_P(dtr);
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
        public IHttpActionResult PrfTurn_Save(PrfTurn obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfTurn_Save(obj);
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
        [Route("turnexist")]
        public IHttpActionResult turnexist_List(int RequestID, int typearea)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    List<PrfTurnCE> dta = _freshProductionService.turnexist_List(typearea);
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

        [HttpPost]
        [Route("receptionFresh")]
        public IHttpActionResult Productivity_ReceptionFresh(PrfTurnCE obj, int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {

                    return Ok(_freshProductionService.TurnProdutivity_ReceptionFresh(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        #region Turn - Listar todos los Turnos activos
        [HttpPost]
        [Route("listurninprocess")]
        public IHttpActionResult PrfTurnInProcess_L(byte TypeShip, byte TypeArea, int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {

                    return Ok(_freshProductionService.PrfTurnInProcess_L(TypeShip, TypeArea));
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




        [HttpPost]
        [Route("turnActive")]
        public IHttpActionResult FrzCtnActiveTurn(PrfTurnCE obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.FrzCtnActiveTurn(obj));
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
        [Route("turnActivePrf")]
        public IHttpActionResult PrfCtnActiveTurn(PrfTurnCE obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfCtnActiveTurn(obj));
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




    }

}