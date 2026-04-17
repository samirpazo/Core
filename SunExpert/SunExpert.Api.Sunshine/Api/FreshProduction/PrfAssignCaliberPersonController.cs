using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/AssigCaliberPerson")]
    public class PrfAssignCaliberPersonController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;
        #endregion

        #region #region Contructor
        public PrfAssignCaliberPersonController(IFreshProductionService _freshproductionService)
        {
            this._freshproductionService = _freshproductionService;

        }
        #endregion

        #region Assig Caliber x Person - Save

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfAssignCaliberPerson_Save([FromBody] PrfAssignCaliberPerson obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfAssignCaliberPerson_Save(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        #endregion

        #region Assig Caliber x Person - Cargar Permisos
        [HttpPost]
        [Route("GetPermissions")]
        public IHttpActionResult PrfAssignCaliberPersontPermissions_S(int PrsID, int VrtID, int requestID)
        {
            try
            {

                if (PrsID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfAssignCaliberPersontPermissions_S(PrsID, VrtID));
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