using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/AssistementDriverVehicle")]
    public class AssistementDriverVehicleController : BaseApiController
    {
        #region Variables
        private ITechnicalAssistanceService _technicalAssistanceService;
        private IHttpActionResult status;

        #endregion

        #region Constructor
        public AssistementDriverVehicleController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        #endregion

        //[HttpPost]
        //[Route("pagination")]
        //public IHttpActionResult TasAssistementDriverVehiclePagination([FromBody] DataTableRequest dtr, int requestID)
        //{
        //    if (dtr != null && requestID > 0)
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //        if (usrCurrent == requestID)
        //        {

        //            DataTableAdapter dta = _technicalAssistanceService.TasAssistementDriverVehicle_P(dtr);
        //            return Ok(dta);
        //        }
        //        else
        //            return BadRequest("Credenciales Incorrectas");
        //    }
        //    else
        //        return BadRequest("Credenciales Incorrectas");
        //}




        #region Assignement Vehicle - Driver - Listar vehiculos segun configuracion
        [HttpPost]
        [Route("GetVehicleConfig")]
        public IHttpActionResult TasAssignementDriverVehicle_L(string search, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_technicalAssistanceService.TasAssignementDriverVehicle_L());
                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }


                }
                else { status = BadRequest("Credenciales Incorrectas"); }


                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }




        #endregion








        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasAssistementDriverVehiclePagination([FromBody] DataTableRequest dtr, int requestID)
        {
            if (dtr != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    DataTableAdapter dta = _technicalAssistanceService.TasAssistementDriverVehicle_P(dtr);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }


        #region Asignement Driver Vehicle - Save
        [HttpPost]
        [Route("saveA")]
        public IHttpActionResult AssistementDriverVehicle_Save(TasAssistementDriverVehicle obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_technicalAssistanceService.AssistementDriverVehicle_Save(obj));
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {

                status = BadRequest(ex.GetBaseException().Message);
            }

            return status;

        }
        #endregion


        [HttpPost]
        [Route("getvehiclebycarrier")]
        public IHttpActionResult TasAssistementDriverVehicleByCarrier_S(string dni)
        {
            try
            {
                TasAssistementDriverVehicleCE obj = _technicalAssistanceService.TasAssistementDriverVehicleByCarrier_S(dni);
                return Ok(obj);
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("listVehicle")]
        public IHttpActionResult listVehicle(byte typeCharge, int Quantity, string VehPlate, int requestID)
        {
            try
            {
                TasVehicleFilter objFilter = new TasVehicleFilter();
                objFilter.typeCharge = typeCharge;
                objFilter.Quantity = Quantity;
                objFilter.VehPlate = VehPlate;

                List<TasAssistementDriverVehicleCE> obj = _technicalAssistanceService.listVehicle(objFilter);
                return Ok(obj);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
