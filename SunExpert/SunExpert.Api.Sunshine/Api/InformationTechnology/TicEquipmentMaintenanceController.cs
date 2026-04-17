//using Microsoft.Office.Interop.Word;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.ServiceInterface;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{
    [Authorize]
    [RoutePrefix("api/equipmentmaintenance")]
    public class TicEquipmentMaintenanceController : BaseApiController
    {
        private IInformationTechnologyService _informationTechnologyService;
        private IHttpActionResult status;

        public TicEquipmentMaintenanceController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TicEquipmentMaintenance_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicEquipmentMaintenance_P(obj);
                        return Ok(model);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");

            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("paginationEquipment")]
        public IHttpActionResult TicEquipmentMaintenanceDetail_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _informationTechnologyService.TicEquipmentMaintenanceDetail_P(obj);
                        return Ok(model);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");

            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPost]
        [Route("save")]
        public IHttpActionResult TicEquipmentMaintenance_I(TicEquipmentMaintenanceGroup obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipmentMaintenance_I(obj));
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
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("listGetSupportStaff")]
        public IHttpActionResult TicEquipmentMaintenance_L(TicEquipmentMaintenanceListFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _informationTechnologyService.TicEquipmentMaintenance_L(obj);
                    return Ok(model);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("getMaintenanceByID")]
        public IHttpActionResult TicEquipmentMaintenance_GetMaintenanceByID(int TemID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipmentMaintenance_GetMaintenanceByID(TemID));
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
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        [HttpDelete]
        [Route("deleteMaintenanceByID")]
        public IHttpActionResult TicEquipmentMaintenance_D(int TemID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_informationTechnologyService.TicEquipmentMaintenance_D(TemID));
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
        [Route("TicEquipmentMaintenanceGroupDetail")]
        public IHttpActionResult TicEquipmentMaintenanceGroup_Detail(int EmgID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TicEquipmentMaintenanceGroupDetailCE> dta = _informationTechnologyService.TicEquipmentMaintenanceGroup_Detail(EmgID);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }


        [HttpGet]
        [Route("ReprogramList")]
        public IHttpActionResult TicEquipmentMaintenanceDetailReprogram_List(int EmgID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TicEquipmentMaintenanceDetailReprograListCE> dta = _informationTechnologyService.TicEquipmentMaintenanceDetailReprogram_List(EmgID);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }


    }
}