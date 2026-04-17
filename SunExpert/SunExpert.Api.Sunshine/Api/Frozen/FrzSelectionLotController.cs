using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/selectionlot")]
    public class FrzSelectionLotController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        ISecurityService _securityService;

        public FrzSelectionLotController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzSelectionLot_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzSelectionLot_P(dtr);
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
        [Route("uploadSap")]
        public IHttpActionResult FrzSelectionLot_SAP(FrzSelectionLotCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = requestID });
                    if (usrCurrent == requestID)
                    {
                        _frozenProductionService.FrzSelectionLot_SAP(obj, userSAP);
                        return Ok();
                    }
                    else
                    {
                        return BadRequest("Credenciales incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


    }
}