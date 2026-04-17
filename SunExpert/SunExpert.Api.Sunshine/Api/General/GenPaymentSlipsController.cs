using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/GenPaymentSlips")]
    public class GenPaymentSlipsController : BaseApiController
    {
        IGeneralService _generalService;
        public GenPaymentSlipsController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("getPaymentSlipsDB")]
        public IHttpActionResult GenPaymentSlips_List(string PrsDocumentNumber, int PspReceived, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<GenPaymentSlipsCE> dta = _generalService.GenPaymentSlips_List(PrsDocumentNumber, PspReceived);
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
        [Route("paymentSlipsUpdate")]
        public IHttpActionResult GenPaymentSlips_U(GenPaymentSlipsUpdate obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        GenPaymentSlipsCE dta = _generalService.GenPaymentSlips_U(obj);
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
    }
}
