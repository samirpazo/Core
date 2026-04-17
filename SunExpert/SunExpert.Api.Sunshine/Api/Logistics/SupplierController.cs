using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.ServiceInterface;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/supplier")]
    public class SupplierController : BaseApiController
    {

        private ILogisticsService _logisticsService;

        public SupplierController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }
        [HttpPost]
        [Route("save")]
        public IHttpActionResult LgsSupplierSave([FromBody] LgsSupplier dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    _logisticsService.LgsSupplier_Save(dtr);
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
        [Route("pagination")]
        public IHttpActionResult LgsSupplierPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _logisticsService.LgsSupplier_P(dtr);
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
        [Route("SupplierContacts")]
        public IHttpActionResult LgsSupplierContact_L(string SupID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_logisticsService.LgsSupplierContact_L(SupID));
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
        [Route("Suppliersearch")]
        public IHttpActionResult LgsSupplier_search(string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_logisticsService.LgsSupplier_search(search));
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
        [Route("SupplierByRuc")]
        public IHttpActionResult LgsSupplier_ByRuc(LgsSupplierFilter flt, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_logisticsService.LgsSupplier_ByRuc(flt));
                }
                else
                    return BadRequest("Credenciales Incorrectas");

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
