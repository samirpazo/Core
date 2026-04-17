using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/Tank")]
    public class TankController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;
        #endregion

        #region #region Contructor
        public TankController(IFreshProductionService _freshproductionService)
        {
            this._freshproductionService = _freshproductionService;

        }
        #endregion

        #region Tank - listar todas las canastillas formadas
        [HttpPost]
        [Route("GetLayetteFormed")]
        public IHttpActionResult PrfTankLayette_S(string search, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        PrfTankFilter obj = new PrfTankFilter();
                        obj.TypeDestinyName = search;
                        status = Ok(_freshproductionService.PrfTankLayette_S(obj));
                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }


                }
                else { status = BadRequest("Credenciales Incorrectas"); }


                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Tank - Listar todos los tanques
        [HttpPost]
        [Route("GetTank")]
        public IHttpActionResult PrfTank_L(string typeDestinyName, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfTank_L(typeDestinyName));
                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }


                }
                else { status = BadRequest("Credenciales Incorrectas"); }


                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Tank - listar todas las canastillas asignadas a un tanque
        [HttpPost]
        [Route("GetTankDetail")]
        public IHttpActionResult PrfTankDetail_S(int TnkID, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfTankDetail_S(TnkID));
                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }


                }
                else { status = BadRequest("Credenciales Incorrectas"); }


                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Tank - Save
        public IHttpActionResult PrfTank_Save([FromBody] PrfTank obj, int requestID)
        {

            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfTank_Save(obj));

                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }

                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion


    }
}