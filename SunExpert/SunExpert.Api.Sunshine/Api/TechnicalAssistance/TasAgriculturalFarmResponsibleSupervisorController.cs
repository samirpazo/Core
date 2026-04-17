using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{

    [Authorize]
    [RoutePrefix("api/ResponsibleSupervisor")]
    public class TasAgriculturalFarmResponsibleSupervisorController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public TasAgriculturalFarmResponsibleSupervisorController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        [HttpPost]
        [Route("pagination")]

        public IHttpActionResult TasAgriculturalFarmResponsibleSupervisorPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasAgriculturalFarmResponsibleSupervisor_P(dtr);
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
        public IHttpActionResult TasAgriculturalFarmResponsibleSupervisor_Save(TasAgriculturalFarmResponsibleSupervisor obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasAgriculturalFarmResponsibleSupervisor_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("list-with-farms")]
        public IHttpActionResult GetSupervisorsWithFarms(int requestID, int? zonId = null, byte? sizeType = null, byte? typePartner = null)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var list = _technicalAssistanceService.TasSupervisor_ListWithFarms(zonId, sizeType, typePartner);
                    return Ok(list);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.InnerException?.Message ?? e.Message);
            }
        }
    }
}