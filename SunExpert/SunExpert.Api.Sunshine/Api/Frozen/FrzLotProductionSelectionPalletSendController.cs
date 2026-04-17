
using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/lotproductionselectionpalletsend")]
    public class FrzLotProductionSelectionPalletSendController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzLotProductionSelectionPalletSendController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }


        [HttpPost]
        [Route("send")]
        public IHttpActionResult FrzLotProductionSelectionPallet_Send(FrzLotProductionSelectionPalletSend obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPallet_Send(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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


        [HttpPost]
        [Route("update")]
        public IHttpActionResult FrzLotProductionSelectionPallet_U(FrzLotProductionSelectionPalletSend obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPallet_U(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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


        [HttpPost]
        [Route("paginationPrintQR")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_PrintQR([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzLotProductionSelectionPalletSend_PrintQR(dtr);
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
        [Route("paginationlistPrintQR")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_list([FromBody] FrzLotProductionSelectionPalletSendFilter dtr,
                                                                            int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _frozenProductionService.FrzLotProductionSelectionPalletSend_List(dtr);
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
        [Route("GetDetailQR")]
        public IHttpActionResult FrzLotProductionSelectionPalletSendDetail_PrintQR(int LlpID, int requestID)
        {
            try
            {
                if (LlpID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSendDetail_PrintQR(LlpID));
                    }
                    else { return BadRequest("Credenciales Incorrectas"); }


                }
                else { return BadRequest("Credenciales Incorrectas"); }

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }


        [HttpPost]
        [Route("GetDetailsAllQR")]
        public IHttpActionResult LotProductionSelectionPalletDetails_PrintQR(int LlpID, int requestID)
        {
            try
            {
                if (LlpID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletDetails_PrintQR(LlpID));
                    }
                    else { return BadRequest("Credenciales Incorrectas"); }


                }
                else { return BadRequest("Credenciales Incorrectas"); }

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }



        [HttpPost]
        [Route("getlotproductionselectionpalletsend")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_S(FrzLotProductionSelectionPalletSend_SFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int PrsID
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_S(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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


        [HttpPost]
        [Route("searchbyid")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_SearchByLlpID(int LlpID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_SearchByLlpID(LlpID));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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


        #region Lot Production Calibrated - Tranferir Pallet
        [HttpPost]
        [Route("transferParihuela")]
        public IHttpActionResult PrfLotProdSelectionPalletTransfer_I(FrzLotProductionSelectionPalletTransfer obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.PrfLotProdSelectionPalletTransfer_I(obj));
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

        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Calibrado
        [HttpPost]
        [Route("GetKgSelection")]
        public IHttpActionResult FrzLotProdSelectionKG_L([FromBody] FrzLotProdSelectionFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProdSelectionKG_L(obj));
                    }
                    else { return BadRequest("Credenciales Incorrectas"); }


                }
                else { return BadRequest("Credenciales Incorrectas"); }

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }


        #endregion


        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Calibrado Merma
        [HttpPost]
        [Route("GetKgSelectionDecrease")]
        public IHttpActionResult FrzLotProdSelectionDecreaseKG_L([FromBody] FrzLotProdSelectionFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProdSelectionDecreaseKG_L(obj));
                    }
                    else { return BadRequest("Credenciales Incorrectas"); }


                }
                else { return BadRequest("Credenciales Incorrectas"); }

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }




        #endregion

        #region Lot Production Supply - Pagination
        [HttpPost]
        [Route("paginationSupply")]
        public IHttpActionResult FrzLotProdSelection_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzLotProdSelection_P(dtr);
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
        #endregion



        #region Lista de pallets creados a partir de particiones o uniones
        [Route("listpalletpartjoin")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_ListPalletPartJoin(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_ListPalletPartJoin());
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region Seguimiento de donde vino el pallet
        [Route("trackinginformation")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_TrackingInformation(int LlpID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_TrackingInformation(LlpID));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion


        #region Buscar pallet donde esta el pallet en ambiente, tunel, camara o californiano
        [Route("findlocation")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_FindLocation(int LlpID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_FindLocation(LlpID));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region Cancelar ingresos a camaras
        [Route("cancelmaturation")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_CancelMaturation(FrzLotProductionSelectionPalletSendFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _frozenProductionService.FrzLotProductionSelectionPalletSend_CancelMaturation(obj);
                        return Ok();
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        [HttpPost]
        [Route("weighttypeselection")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_Getweighttypeselection(FrzLotProductionSelectionPalletSend_SFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int PrsID
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_Getweighttypeselection(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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
        [HttpPost]
        [Route("weightstateproccess")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_Getstateproccess(FrzLotProductionSelectionPalletSend_SFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int PrsID
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_Getstateproccess(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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
        [HttpPost]
        [Route("weightsisefruit")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_GetweightSiseFruit(FrzLotProductionSelectionPalletSend_SFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int PrsID
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_GetweightSiseFruit(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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
        [HttpPost]
        [Route("weightbyvariaty")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_GetweightVariaty(FrzLotProductionSelectionPalletSend_SFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int PrsID
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_GetweightVariaty(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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