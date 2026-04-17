using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/certifications")]
    public class CertificationsController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public CertificationsController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasCertificationsPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasCertifications_P(dtr);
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
        [Route("save")]
        public IHttpActionResult TasCertifications_Save(TasCertifications obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_technicalAssistanceService.TasCertifications_Save(obj));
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
        [Route("typecertificationlist")]
        public IHttpActionResult TasTypeCertification_List(string Search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasTypeCertification> tcs = _technicalAssistanceService.TasTypeCertification_List(Search);
                    return Ok(tcs);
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
        [Route("typecertificationdetaillist")]
        public IHttpActionResult TasTypeCertificationDetailList(int TcID, string Search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasTypeCertificationDetail> tcds = _technicalAssistanceService.TasTypeCertificationDetail_List(TcID, Search);
                    return Ok(tcds);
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
