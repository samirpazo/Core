using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;


namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{

    [Authorize]
    [RoutePrefix("api/TransportPrice")]
    public class TransportPriceController : BaseApiController
    {

        #region Variables

        private IHttpActionResult status;
        private ITechnicalAssistanceService _technicalAssistanceService;

        #endregion

        #region Constructor
        public TransportPriceController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        #endregion

        #region Transport KMZON

        #region Transport KmZon - Paginated
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasTransportZonKm_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasTransportZonKm_P(dtr);
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }

            return status;
        }
        #endregion

        #region Transport KmZon - Grabar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasTransportZonKm_Save(TasTransportZonKm obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasTransportZonKm_Save(obj));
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
        #endregion

        #endregion

        #region Transport Price

        #region Transport Price - Cargar Zonas

        [HttpPost]
        [Route("GetZon")]
        public IHttpActionResult TasTransportPriceZon_S(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<TasTransportPriceZonCE> list = _technicalAssistanceService.TasTransportPriceZon_S();
                    status = Ok(list);
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                status = BadRequest(e.GetBaseException().Message);
            }

            return status;

        }
        #endregion

        #region Transport Price - Cargar Vehiculos

        [HttpPost]
        [Route("GetVehicle")]
        public IHttpActionResult TasTransportPriceVehicle_S(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<TasTransportPriceVehicleCE> list = _technicalAssistanceService.TasTransportPriceVehicle_S();
                    status = Ok(list);
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                status = BadRequest(e.GetBaseException().Message);
            }

            return status;

        }
        #endregion

        #region Transport Price - Cargar Parameters

        [HttpPost]
        [Route("GetParameters")]
        public IHttpActionResult TasTransportPriceParameters_S([FromBody] TasTransportPriceFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<TasTransportPriceParametersCE> list = _technicalAssistanceService.TasTransportPriceParameters_S(obj);
                    status = Ok(list);
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                status = BadRequest(e.GetBaseException().Message);
            }

            return status;

        }
        #endregion

        #region Transport Price - Get Capacity Vehicle

        [HttpPost]
        [Route("GetVehicleCapacity")]
        public IHttpActionResult TasTransportPriceVehicleCapacity_S(int requestID, int? VehiID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    int resul = _technicalAssistanceService.TranportPriceGetCapacity(VehiID);
                    status = Ok(resul);
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                status = BadRequest(e.GetBaseException().Message);
            }

            return status;

        }
        #endregion

        #region Transport Price - Paginated
        [HttpPost]
        [Route("paginationPrice")]
        public IHttpActionResult TasTransportPrice_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasTransportPrice_P(dtr);
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }

            return status;
        }
        #endregion

        #region Transport Price - Grabar Price
        [HttpPost]
        [Route("savePrice")]
        public IHttpActionResult TasTransportPrice_Save(TasTransportPrice obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    return Ok(_technicalAssistanceService.TasTransportPrice_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #endregion

        #region Transport Payment

        #region Transport Payment - Paginated
        [HttpPost]
        [Route("paginationPayment")]
        public IHttpActionResult TasTransportPayment_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasTransportPayment_P(dtr);
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }

            return status;
        }
        #endregion

        #region Transport Payment - Cargar Area

        [HttpPost]
        [Route("GetAre")]
        public IHttpActionResult TasTransportPaymentAre_S(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<TasTransportAreCE> list = _technicalAssistanceService.TasTransportPaymentAre_S();
                    status = Ok(list);
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                status = BadRequest(e.GetBaseException().Message);
            }

            return status;

        }
        #endregion

        #region Transport Payment - Save
        [HttpPost]
        [Route("savePayment")]
        public IHttpActionResult TasTransportPayment_Save(TasTransportPayment obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasTransportPayment_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #endregion

        #region Transport Payment - Save Adicionales
        [HttpPost]
        [Route("savePaymentAditional")]
        public IHttpActionResult TasTransportPaymentAdtional_Save(TasTransportPaymentAditional obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasTransportPaymentAdtional_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #endregion


        #endregion

        #region Transport Payment Calculate

        #region Transport Payment Calculate - Paginated
        [HttpPost]
        [Route("paginationPaymentCalculate")]
        public IHttpActionResult TasTransportPaymentCalculate_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasTransportPaymentCalculate_P(dtr);
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }

            return status;
        }
        #endregion

        #region Transport Payment  Calculate - Update
        [HttpPost]
        [Route("updatePayment")]
        public IHttpActionResult TasTransportPayment_Up(TasTransportPaymentUp obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAssistanceService.TasTransportPayment_Up(obj);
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

        #endregion

        [HttpPost]
        [Route("GetRecord")]
        public IHttpActionResult TasTransportPaymentCalculate_S(int PymID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    if (PymID != 0)
                    {
                        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                        if (usrCurrent == requestID)
                        {
                            status = Ok(_technicalAssistanceService.TasTransportPaymentCalculate_S(PymID));
                        }
                        else { status = BadRequest("Credenciales Incorrectas"); }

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

        #region Transport Parameters
        #region Transport Parameters - Paginated
        [HttpPost]
        [Route("paginationParameters")]
        public IHttpActionResult TasTransportParameters_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasTransportParameters_P(dtr);
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }

            return status;
        }
        #endregion

        #region Transport Parameters - Grabar
        [HttpPost]
        [Route("saveParameters")]
        public IHttpActionResult TasTransportParameters_Save(TasTransportParameters obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    return Ok(_technicalAssistanceService.TasTransportParameters_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #endregion


    }
}