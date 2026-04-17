using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/TasAdvaceProducerApproval")]
    public class TasAdvanceProducerApprovalController : BaseApiController
    {
        ITechnicalAssistanceService _technicalAssistanceService;

        public TasAdvanceProducerApprovalController(ITechnicalAssistanceService technicalAssistanceService)
        {
            _technicalAssistanceService = technicalAssistanceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasAdvanceProducerApproval_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasAdvanceProducerApproval_P(dtr);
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
        [Route("byid")]
        public IHttpActionResult TasAdvanceProducerApproval_ByID(TasAdvanceProducerCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        return Ok(_technicalAssistanceService.TasAdvanceProducerApproval_ByID(dtr));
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
        [Route("savemasive")]
        public IHttpActionResult TasAdvanceProducerApproval_SMasive(List<SecApprovalTransactionCE> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    if (obj != null)
                    {
                        foreach (var dto in obj)
                        {
                            dto.UsrCreateID = requestID;
                            _technicalAssistanceService.TasAdvanceProducerApproval_SMasive(dto);
                        }
                    }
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
        [Route("ApprovalTrackingList")]
        public IHttpActionResult TasApprovalTransactionListStatus_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _technicalAssistanceService.TasApprovalTransactionListStatus_P(dtr);
                        return Ok(da);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Sin Datos");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


    }
}