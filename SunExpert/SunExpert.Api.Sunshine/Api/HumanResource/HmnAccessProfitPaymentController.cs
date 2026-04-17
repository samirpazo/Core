using System;
using System.Collections.Generic;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    public class HmnAccessProfitPaymentController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnAccessProfitPaymentController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }
        [HttpPost]
        [Route("api/humanresource/AccessProfitPayment/pagination")]

        public IHttpActionResult HmnAccessProfitPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    DataTableAdapter dta = _humanresourceService.HmnAccessProfitPayment_P(dtr);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("api/humanresource/AccessProfitPayment/save")]
        public IHttpActionResult HmnAccessProfitSave([FromBody] HmnAccessProfitPayment dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    _humanresourceService.HmnAccessProfitPaymentSave(dtr);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("api/humanresource/AccessProfitPayment/saveMassive")]
        public IHttpActionResult HmnAccessProfitSaveMassive([FromBody] List<HmnAccessProfitPayment> dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    _humanresourceService.HmnAccessProfitPaymentSaveMassive(dtr);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
    }
}
