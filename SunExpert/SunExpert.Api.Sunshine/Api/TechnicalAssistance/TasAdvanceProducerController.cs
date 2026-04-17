using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Security.Domain;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/AdvanceProducer")]
    public class TasAdvanceProducerController : BaseApiController
    {
        ITechnicalAssistanceService _technicalAssistanceService;
        ISecurityService _securityService;

        public TasAdvanceProducerController(ITechnicalAssistanceService technicalAssistanceService)
        {
            _securityService = (ISecurityService)(new SecurityService());
            _technicalAssistanceService = technicalAssistanceService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasAdvanceProducer_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _technicalAssistanceService.TasAdvanceProducer_P(dtr);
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

        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasAdvanceProducer_Save([FromBody] TasAdvanceProducer obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    obj = _technicalAssistanceService.TasAdvanceProducer_Save(obj);
                    return Ok(obj);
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
        [Route("byId")]
        public IHttpActionResult TasAdvanceProducer_ById(TasAdvanceProducerFilter flt, int requestID)
        {
            try
            {
                if (flt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_technicalAssistanceService.TasAdvanceProducer_ById(flt));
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
        [Route("Details")]
        public IHttpActionResult TasAdvanceProducerDetail_P([FromBody] DataTableRequest dtr, int AdpID, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _technicalAssistanceService.TasAdvanceProducerDetail_P(dtr, AdpID);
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


        [HttpPost]
        [Route("SaveItemDetail")]
        public IHttpActionResult TasAdvanceProducerDetail_Save([FromBody] TasAdvanceProducerDetail obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    obj = _technicalAssistanceService.TasAdvanceProducerDetail_Save(obj);
                    return Ok(obj);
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
        [Route("user")]
        public IHttpActionResult users(TasRequirementPermitCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_technicalAssistanceService.TasRequirementPermit_ListUser(obj));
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
        [Route("getCircuits")]
        public IHttpActionResult TasAdvanceProducer_GetCircuits(SecApprovalTransactionCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_technicalAssistanceService.TasAdvanceProducer_GetCircuits(obj));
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
        [Route("getResponsibles")]
        public IHttpActionResult TasAdvanceProducerResponsibles_L(int FltID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        return Ok(_technicalAssistanceService.TasAdvanceProducerResponsibles_L(FltID));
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


        [HttpPost]
        [Route("saveListAttachment")]
        public IHttpActionResult TasAdvanceProducerAttachment_SaveList(List<TasAdvanceProducerAttachment> list, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasAdvanceProducerAttachment_SaveList(list));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("listTasAdvanceProducerAttachment")]
        public IHttpActionResult TasAdvanceProducerAttachment_P(int AdpID, int requestID)
        {
            try
            {
                if (AdpID != 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _technicalAssistanceService.TasAdvanceProducerAttachment_P(AdpID);
                        return Ok(dta);
                    }
                    else return BadRequest("Credeciales incorrectas");
                }
                else
                    return BadRequest("Credeciales incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("FarmLots")]
        public IHttpActionResult TasAdvanceProducerFarmLot_P([FromBody] DataTableRequest dtr, int AdpID, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _technicalAssistanceService.TasAdvanceProducerFarmLot_P(dtr, AdpID);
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
        [HttpPost]
        [Route("SyncSAP")]
        public async Task<IHttpActionResult> TasAdvanceProducer_SyncSAP(int AdpID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = requestID });
                    bool result = await _technicalAssistanceService.TasAdvanceProducer_SyncSAP(AdpID, userSAP, requestID);
                    return Ok(new { success = result });
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
    }
}