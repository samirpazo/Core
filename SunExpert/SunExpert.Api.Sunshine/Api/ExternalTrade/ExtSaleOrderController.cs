using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Security.Domain;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;
using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/extsaleorder")]
    public class ExtSaleOrderController : BaseApiController
    {
        private IExternalTradeService _externalTradeService;
        ISecurityService _securityService;
        public ExtSaleOrderController(IExternalTradeService _externalTradeService)
        {
            _securityService = (ISecurityService)(new SecurityService());
            this._externalTradeService = _externalTradeService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ExtSaleOrder_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _externalTradeService.ExtSaleOrder_P(dtr);
                    return Ok(dta);
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("paginationOV")]
        public IHttpActionResult ExtSaleOrder_POV([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _externalTradeService.ExtSaleOrder_POV(dtr);
                    return Ok(dta);
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }


        #region Paginacion de detalle de orden de venta
        [HttpPost]
        [Route("detailbydocentry")]
        public IHttpActionResult ExtSaleOrderDetail_SearchByDocentry(ExtSaleOrderCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtSaleOrderDetail_SearchByDocentry(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        #endregion

        [HttpPost]
        [Route("ordersalesbydocentry")]
        public IHttpActionResult ExtSaleOrderDetail_OSByDocEntry(ExtSaleOrderOVCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtSaleOrderDetail_OSByDocEntry(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("list_selected")]
        public IHttpActionResult ExtSaleOrder_listSelected(ExtSaleOrderDefinitionCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtSaleOrder_listSelected(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("list_modal_search")]
        public IHttpActionResult ExtSaleOrder_listModalSearch(ExtSaleOrderDefinitionCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtSaleOrder_listModalSearch(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public async Task<IHttpActionResult> ExtSaleOrder_save(ExtSaleOrderOVCE obj, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = requestID });
                bool result = await _externalTradeService.ExtSaleOrder_save(obj, userSAP);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("searchforguidebydocnum")]
        public IHttpActionResult ExtSaleOrder_SearchForGuideByDocNum(ExtSaleOrderCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtSaleOrder_SearchForGuideByDocNum(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("getguianumber")]
        public IHttpActionResult ExtSaleOrder_GetGuiaNumber(ExtSaleOrderOVCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (obj == null || obj.DocEntry <= 0)
                        return BadRequest("DocEntry inválido.");

                    string guiaNumber = _externalTradeService.ExtSaleOrder_GetGuiaNumberByDocEntry(obj.DocEntry);

                    if (string.IsNullOrEmpty(guiaNumber))
                        return BadRequest("No se encontró una guía de remisión asociada a esta Orden de Venta.");

                    return Ok(guiaNumber);
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
