
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using SunExpert.Sale.Service;
using SunExpert.Sale.ServiceInterface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Sale
{
    [Authorize]
    [RoutePrefix("api/SleCampaignSalesOrder")]
    public class SleCampaignSalesOrderController : BaseApiController
    {
        private ISaleService _saleService;
        private IHttpActionResult status;

        public SleCampaignSalesOrderController(ISaleService _saleService)
        {
            this._saleService = _saleService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult SleCampaignSalesOrder_L(SleCampaignSalesOrderFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_saleService.SleCampaignSalesOrder_L(obj));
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
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult SleCampaignSalesOrder_S(SleCampaignSalesOrder obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_saleService.SleCampaignSalesOrder_S(obj));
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