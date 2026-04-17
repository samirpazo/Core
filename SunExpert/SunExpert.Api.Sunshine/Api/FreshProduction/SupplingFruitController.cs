using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.Service.Functions;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{

    [Authorize]
    [RoutePrefix("api/supplingfruit")]
    public class SupplingFruitController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public SupplingFruitController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        #region obtener todos los datos para el reporte de abastecimiento de fruta en excel
        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfSupplingFruit_R(PrfSupplingFruitFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfSupplingFruitCE> list = _freshProductionService.PrfSupplingFruit_R(obj);
                    return Ok(list);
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


        #region pasar los datos a un reporte de excel
        [HttpPost]
        [Route("PrfSupplingFruitExcel")]
        public HttpResponseMessage PrfSupplingFruitExcel_R(List<PrfSupplingFruitCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = ConvertToDataTable.ToDataTable(obj);

                    fileName = "Reporte de abastecimiento de fruta";
                    filter = "";
                }
                else
                {
                    dt = new DataTable();
                }

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception e)
            {
                throw e.GetBaseException();

            }
        }
        #endregion

    }
}