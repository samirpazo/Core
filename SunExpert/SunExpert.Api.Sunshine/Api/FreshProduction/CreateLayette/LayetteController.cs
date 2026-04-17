using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize.PrfLayette;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction.CreateLayette
{
    [Authorize]
    [RoutePrefix("api/Layette")]
    public class LayetteController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;
        #endregion

        #region #region Contructor
        public LayetteController(IFreshProductionService _freshproductionService)
        {
            this._freshproductionService = _freshproductionService;

        }
        #endregion

        #region Layette - Listar todas para Parihuelas de USA
        [HttpPost]
        [Route("GetPalletUSA")]
        public IHttpActionResult PrfLayettePallet_L(PrfLayetteFilterCE obj, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLayettePallet_L(obj));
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

        #region Layette - Listar todas las canastillas
        [HttpPost]
        [Route("GetLayette")]
        public IHttpActionResult PrfLayette_S(int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLayette_S());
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

        #region Layette - Listar Parihuela asignada a una Canastilla
        [HttpPost]
        [Route("GetLayetteDetail")]
        public IHttpActionResult PrfLayetteDetail_S([FromBody] PrfLayetteFilter obj, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLayetteDetail_S(obj));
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

        #region Layette - Save

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfLayette_Save([FromBody] PrfLayette obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLayette_Save(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        #endregion 

        #region Layette - Save envio a congelado

        [HttpPost]
        [Route("saveFrozen")]
        public IHttpActionResult PrfLayetteFrozen_Save([FromBody] PrfLayetteFrozen obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLayetteFrozen_Save(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        #endregion

        #region Layette - Guardar para reproceso

        [HttpPost]
        [Route("saveRework")]
        public IHttpActionResult PrfLayetteRework_Save([FromBody] PrfLayetteRework obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLayetteRework_Save(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        #endregion

        #region Layette - Listar Canastillas formada, ya pasada por el proceso de hidro
        [HttpPost]
        [Route("GetLayetteFormed")]
        public IHttpActionResult PrfLayetteFormed_L([FromBody] PrfLayetteFilter obj, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLayetteFormed_L(obj));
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

        #region Obtencion posiciones de canastillas
        [HttpPost]
        [Route("listLayettePosition")]
        public IHttpActionResult PrfLayettePosition_L(PrfLayettePositionCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfLayettePositionCE> list = _freshproductionService.PrfLayettePosition_L(obj);
                    return Ok(list);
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
        #endregion

        #region Layette - Guardar Poscion 

        [HttpPost]
        [Route("updatePosition")]
        public IHttpActionResult PrfLayetteUpdatePosition_U([FromBody] PrfLayetteDetail obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLayetteUpdatePosition_U(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        #endregion

        #region Posicion canastillas
        [HttpPost]
        [Route("savePosition")]
        public IHttpActionResult PrfLayettePosition_S(PrfLayettePosition obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshproductionService.PrfLayettePosition_S(obj));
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
        [Route("paginationPosition")]
        public IHttpActionResult PrfLayettePosition_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _freshproductionService.PrfLayettePosition_P(dtr);
                    return Ok(dta);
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





        #endregion

        #region Obtener canastillas en piso
        [HttpPost]
        [Route("lytDetailonfloor")]
        public IHttpActionResult PrfLayetteDetailOnFloor_L(int lytID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshproductionService.PrfLayetteDetailOnFloor_L(lytID));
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
        [Route("lytDetailTableonfloor")]
        public IHttpActionResult PrfLayetteDetailTableOnFloor_L(PrfLayetteDetailTableOnFloorCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshproductionService.PrfLayetteDetailTableOnFloor_L(obj));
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
        [Route("lytonfloor")]
        public IHttpActionResult PrfLayetteOnFloor_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshproductionService.PrfLayetteOnFloor_L());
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
        [Route("lytonfloorPickUp")]
        public IHttpActionResult PrfLayetteOnFloorPickUp(PrfLayetteDetailOnFloorCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshproductionService.PrfLayetteOnFloorPickUp(obj));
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
        #endregion
    }
}