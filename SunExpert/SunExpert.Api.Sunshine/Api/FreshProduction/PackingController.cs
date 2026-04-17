using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/Packing")]
    public class PackingController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;
        private ISecurityService _securityService;
        #endregion

        #region #region Contructor
        public PackingController(IFreshProductionService _freshproductionService, ISecurityService _securityService)
        {
            this._freshproductionService = _freshproductionService;
            this._securityService = _securityService;

        }
        #endregion

        //#region Packing - Cargar Clientes
        //[HttpPost]
        //[Route("GetCustomer")]
        //public IHttpActionResult PrfPackingCustomer_S(string search, int requestID)
        //{
        //    try
        //    {
        //        PrfPackingFilter obj = new PrfPackingFilter();
        //        obj.search = search;

        //        if (requestID > 0)
        //        {
        //            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //            if (usrCurrent == requestID)
        //            {
        //                status = Ok(_freshproductionService.PrfPackingCustomer_S(obj));
        //            }
        //            else { status = BadRequest("Credenciales Incorrectas"); }


        //        }
        //        else { status = BadRequest("Credenciales Incorrectas"); }


        //        return status;
        //    }
        //    catch (Exception e)
        //    {
        //        return BadRequest(e.GetBaseException().Message);
        //    }
        //}
        //#endregion

        //#region Packing - Cargar Orden Produccion
        //[HttpPost]
        //[Route("GetOrderProduction")]
        //public IHttpActionResult PrfPackingOrderProduction_S(string UwoCustomerID, 
        //                                                     byte TypeCultive, 
        //                                                     string search, 
        //                                                     int requestID)
        //{
        //    try
        //    {
        //        PrfPackingFilter obj = new PrfPackingFilter();
        //        obj.search = search;
        //        obj.UwoCustomerID = UwoCustomerID;
        //        obj.TypeCultive = TypeCultive;


        //        if (obj != null && requestID > 0)
        //        {
        //            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //            if (usrCurrent == requestID)
        //            {
        //                status = Ok(_freshproductionService.PrfPackingOrderProduction_S(obj));
        //            }
        //            else { status = BadRequest("Credenciales Incorrectas"); }


        //        }
        //        else { status = BadRequest("Credenciales Incorrectas"); }


        //        return status;
        //    }
        //    catch (Exception e)
        //    {
        //        return BadRequest(e.GetBaseException().Message);
        //    }
        //}
        //#endregion

        #region Packing - Open Conection SAP
        [HttpPost]
        [Route("saveSAP")]
        public IHttpActionResult PrfPackingSave_SAP([FromBody] PrfPackingSAP obj, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });

                if (obj != null && userSAP != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        //validar en Sap
                        //var palletValidate = _freshproductionService.PrfPackingValidateSAP(Convert.ToInt32(obj.PltID));

                        //if (palletValidate[0].PltState == 2)
                        //{
                        //    return BadRequest("El Pallet ya esta cargado a Sap");
                        //}

                        status = Ok(_freshproductionService.PrfPackingSAP_Save(obj, userSAP));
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

        [HttpPost]
        [Route("saveSAPDemo")]
        public async Task<IHttpActionResult> PrfPackingSave_SAPDemo([FromBody] PrfPackingSAP obj, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });

                if (obj != null && userSAP != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(await _freshproductionService.PrfPackingSAP_SaveDemo(obj, userSAP));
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


        #region Actualizar estadp de subidp a sap
        [HttpPost]
        [Route("updatesapsami")]
        public IHttpActionResult PrfPackingUpdateStateSAP(int PltID, string KeyOrderProduction, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _freshproductionService.PrfPackingUpdateStateSAP(PltID, KeyOrderProduction);
                        status = Ok();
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

        #region Packing - Load Orden de Fabricacion
        [HttpPost]
        [Route("GetOrderFabrication")]
        public IHttpActionResult LoadOrderFabrication(int UwoOrderProductionID, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });

                if (UwoOrderProductionID != 0 && userSAP != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.LoadOrderFabrication(UwoOrderProductionID, userSAP));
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

        [HttpPost]
        [Route("GetOrderFabricationDemo")]
        public async Task<IHttpActionResult> LoadOrderFabricationDemo(int UwoOrderProductionID, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });

                if (UwoOrderProductionID != 0 && userSAP != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(await _freshproductionService.LoadOrderFabricationDemo(UwoOrderProductionID, userSAP));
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

        #region Packing - Cargar Lote Produccion
        [HttpPost]
        [Route("GetLotProduction")]
        public IHttpActionResult PrfPackingLotProduction_S([FromBody] PrfPackingFilter obj,
                                                    int requestID)
        {
            try
            {

                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfPackingLotProduction_S(obj));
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

        #region Packing - Cargar Nro Pedido
        [HttpPost]
        [Route("GetOrder")]
        public IHttpActionResult PrfPackingOrder_S([FromBody] PrfPackingFilter obj,
                                                    int requestID)
        {
            try
            {

                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfPackingOrder_S(obj));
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

        #region Packing - Search Parihuela
        [HttpPost]
        [Route("GetStretcher")]
        public IHttpActionResult PrfPackingStretcher_S([FromBody] PrfPackingFilter obj, int requestID)
        {
            try
            {

                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfPackingStretcher_S(obj));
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

        #region Packing - Search
        [HttpPost]
        [Route("GetSearch")]
        public IHttpActionResult PrfPackingSearch_S([FromBody] PrfPackingFilter obj, int requestID)
        {
            try
            {

                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfPackingSearch_S(obj));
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

        #region Packing - Detail
        [HttpPost]
        [Route("GetDetail")]
        public IHttpActionResult PrfPackingDetail_S([FromBody] PrfPackingFilter obj, int requestID)
        {
            try
            {

                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfPackingDetail_S(obj));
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

        #region Packing - Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfPacking_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfPacking_P(dtr);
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

        #region Packing - Save

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfPacking_Save([FromBody] PrfPacking obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfPacking_Save(obj));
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

        #region Packing - Ocultar Parihuela

        [HttpPost]
        [Route("hideParihuela")]
        public IHttpActionResult PrfPackingParihuela_Hide(PrfPackingParihuelaHideCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (obj == null)
                {
                    status = BadRequest("ID = 0");
                }
                if (usrCurrent == requestID)
                {
                    _freshproductionService.PrfPackingParihuela_Hide(obj, requestID);
                    status = Ok();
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

        #region RE-Packing - Search
        [HttpPost]
        [Route("GetRePackingSearch")]
        public IHttpActionResult PrfREPackingSearch_S([FromBody] PrfPackingFilter obj, int requestID)
        {
            try
            {

                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfREPackingSearch_S(obj));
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


        #region Packing - Listar
        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfPacking_L(byte TypeDestinity, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<PrfPackingCE> list = _freshproductionService.PrfPacking_L(TypeDestinity);
                        return Ok(list);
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
        #endregion


        #region Actualizar OrdID en PrfPallet
        [HttpPost]
        [Route("updateord")]
        public IHttpActionResult PrfPacking_UpdateOrd(string OrdID, string OrdIDOLD, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _freshproductionService.PrfPacking_UpdateOrd(OrdID, OrdIDOLD);
                        return Ok();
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
        #endregion


        #region Packing - Listar
        [HttpPost]
        [Route("ValidateSAP")]
        public IHttpActionResult PrfPackingValidateSAP(int pltID, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<PrfPackingCE> list = _freshproductionService.PrfPackingValidateSAP(pltID);
                        return Ok(list);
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
        #endregion


        #region Packing - Listar
        [HttpPost]
        [Route("searchLotsUsed")]
        public IHttpActionResult SearchLotsUsed(PrfPackingCE obj, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<PrfPackingDetailCE> list = _freshproductionService.SearchLotsUsed(obj);
                        return Ok(list);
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
        #endregion


        #region Packing - 
        [HttpPost]
        [Route("syncSap")]
        public IHttpActionResult PrfPacking_syncSap(PrfPackingCE obj, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        PrfPackingCE list = _freshproductionService.PrfPacking_syncSap(obj);
                        return Ok(list);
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
        #endregion
    }
}