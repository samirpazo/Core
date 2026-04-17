using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/PrfClosePallet")]
    public class PrfClosePalletController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;
        private ISecurityService _securityService;
        #endregion

        #region #region Contructor
        public PrfClosePalletController(IFreshProductionService _freshproductionService, ISecurityService _securityService)
        {
            this._freshproductionService = _freshproductionService;
            this._securityService = _securityService;

        }
        #endregion

        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfClosePallet_L(PrfClosePalletFilter obj, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfClosePallet_L(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("closePallet")]
        public async Task<IHttpActionResult> PrfClosePallet_S(PrfClosePalletSFilter obj, int UssUserID, int requestID)
        {

            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });

                if (obj != null && userSAP != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(await _freshproductionService.PrfClosePallet_S(obj, userSAP));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
    }
}