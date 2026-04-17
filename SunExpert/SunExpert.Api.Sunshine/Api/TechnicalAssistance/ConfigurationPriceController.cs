using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/ConfigurationPrice")]
    public class ConfigurationPriceController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAsistanceService;
        public ConfigurationPriceController(ITechnicalAssistanceService _technicalAssistanceServis)
        {
            this._technicalAsistanceService = _technicalAssistanceServis;
        }
        [HttpPost]
        [Route("save")]
        public IHttpActionResult ConfigurationPrice_Save(TasConfigurationPrise obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAsistanceService.ConfigurationPrice_Save(obj);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }

        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ConfigurationPrice_Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _technicalAsistanceService.ConfigurationPrice_P(dtr);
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
        [Route("listCategoryPayment")]
        public IHttpActionResult Payment_list(string search, int typeCultive, int TypeDestiny, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasPaymentCategoryCE> list = _technicalAsistanceService.Payment_list(search, typeCultive, TypeDestiny);
                    return Ok(list);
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
        [Route("saveMasive")]
        public IHttpActionResult ConfigurationPrice_SaveMasive(List<TasConfigurationPrise> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAsistanceService.ConfigurationPrice_SaveMasive(obj);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }

        }
    }
}