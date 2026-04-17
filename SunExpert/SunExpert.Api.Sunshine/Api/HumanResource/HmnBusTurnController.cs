using System;
using System.Web;
using System.Web.Http;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/hmnbusturn")]
    public class HmnBusTurnController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnBusTurnController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        #region Insertar un turno de bus - cuando inicie o termine
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnBusTurn_Save([FromBody] HmnBusTurn obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj = _humanresourceService.HmnBusTurn_Save(obj);

                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        #endregion


        #region Insertar un ingreso al bus
        [HttpPost]
        [Route("saveentrypersonbus")]
        public IHttpActionResult HmnEntryPersonBus_Save([FromBody] HmnEntryPersonBus obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj = _humanresourceService.HmnEntryPersonBus_Save(obj);

                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        #endregion

        #region Validar si hay un turno activo
        [HttpPost]
        [Route("busturnactive")]
        public IHttpActionResult HmnBusTurn_Active(HmnBusTurnCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj = _humanresourceService.HmnBusTurn_Active(obj);

                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion


        #region Obtener cuantas personas van subiendo
        [HttpPost]
        [Route("quantitypersonbyturnactive")]
        public IHttpActionResult HmnEntryPersonBus_QuantityByTurnActive(HmnBusTurnCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj = _humanresourceService.HmnEntryPersonBus_QuantityByTurnActive(obj);

                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

    }
}