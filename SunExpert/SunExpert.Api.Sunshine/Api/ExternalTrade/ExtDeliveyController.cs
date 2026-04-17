

using SunExpert.ExternalTrade.Domain.Filter;
using SunExpert.ExternalTrade.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using System;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using System.IO;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/delivery")]
    public class ExtDeliveyController : BaseApiController
    {
        private IExternalTradeService _externalTradeService;
        //ISecurityService _securityService;

        public ExtDeliveyController(IExternalTradeService _externalTradeService)
        {
            //_securityService = (ISecurityService)(new SecurityService());
            this._externalTradeService = _externalTradeService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ExtDelivery_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _externalTradeService.ExtDelivery_P(dtr);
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


        #region Pallets Entrega
        [HttpPost]
        [Route("pallets")]
        public IHttpActionResult ExtDeliveryPallets_L([FromBody] ExtSaleOrderFilter flt, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtDeliveryPallets_L(flt));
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


        #region Pallets Entrega
        [HttpPost]
        [Route("summary")]
        public IHttpActionResult ExtDeliverySummary_L([FromBody] ExtSaleOrderFilter flt, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtDeliverySummary_L(flt));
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


        #region Pallets Entrega
        [HttpPost]
        [Route("detail")]
        public IHttpActionResult ExtDeliveryDetail_L([FromBody] ExtSaleOrderFilter flt, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtDeliveryDetail_L(flt));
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

        #region Reporte Entrega
        [HttpPost]
        [Route("report")]
        public IHttpActionResult ExtDeliveryDetail_R(ExtSaleOrderFilter filter, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTable dta = _externalTradeService.ExtDeliveryDetail_R(filter);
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

        #region Descargar Reporte Entrega
        [HttpPost]
        [Route("excel")]
        public HttpResponseMessage HmnHoursWorked_Excel(ExtSaleOrderFilter obj, int requestID)
        {

            if (obj != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    DataTable table = _externalTradeService.ExtDeliveryDetail_R(obj);

                    var resp = new HttpResponseMessage()
                    {
                        Content = new StreamContent(this.GetExcelGeneral(table, "REPORTE ENTREGA", " CLIENTE COD. " + obj.CustomerID).FileStream)
                    };
                    resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    return resp;
                }
                else
                    return null;
            }
            else
                return null;
        }
        #endregion

        #region Reporte por Contenedor Entrega
        [HttpPost]
        [Route("report_container")]
        public IHttpActionResult ExtDeliveryDetail_RContainer(ExtSaleOrderFilter dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_externalTradeService.ExtDeliveryDetail_RContainer(dtr));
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
        [Route("excel_container")]
        public HttpResponseMessage ExtDeliveryDetail_RContainer_Excel(ExtSaleOrderFilter dtr, int requestID)
        {
            if (dtr != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var stream = _externalTradeService.ExtDeliveryDetail_RContainer_Excel(dtr);
                    
                    var resp = new HttpResponseMessage()
                    {
                        Content = new StreamContent(stream)
                    };
                    resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                    {
                        FileName = "Reporte_Contenedor.xlsx"
                    };
                    return resp;
                }
                else
                    return null;
            }
            else
                return null;
        }
        #endregion
    }
}