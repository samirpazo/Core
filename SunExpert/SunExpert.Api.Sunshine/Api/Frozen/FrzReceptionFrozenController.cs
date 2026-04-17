using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.HumanResource.Domain;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/receptionfrozen")]
    public class FrzReceptionFrozenController : BaseApiController
    {
        #region Variables
        private IFrozenProductionService _frozenProductionService;
        private ISecurityService _securityService;
        private IGeneralService _generalService;        
        #endregion

        #region Contructor
        public FrzReceptionFrozenController(IFrozenProductionService _frozenProductionService, ISecurityService _securityService, IGeneralService _generalService)
        {
            this._frozenProductionService = _frozenProductionService;
            this._securityService = _securityService;
            this._generalService = _generalService;
        }
        #endregion

        #region Subir a SAP
        [HttpPost]
        [Route("loadsap")]
        public IHttpActionResult LoadSap([FromBody] FrzReceptionFrozenSapCE alb, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });
                if (alb != null && userSAP != null && requestID > 0)
                {
                    var filter = new GenParameterFilter { PrmName = "ReceptionFrozenCaliber" };
                    GenParameterCE respList = _generalService.GenParameter_Search(filter);

                    if (respList?.PrmValue == "1")
                    {
                        _frozenProductionService.LoadSapNew(userSAP, alb);
                    }
                    else
                    {
                        _frozenProductionService.LoadSap(userSAP, alb);
                    }                  
                    //_frozenProductionService.LoadSap(userSAP, alb);
                    return Ok();
                }
                else
                {
                    return BadRequest("Usuario Invalido");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("loadsapDemo")]
        public async Task<IHttpActionResult> LoadSapDemo([FromBody] FrzReceptionFrozenSapCE alb, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });
                if (alb != null && userSAP != null && requestID > 0)
                {
                    await _frozenProductionService.LoadSapDemo(userSAP, alb);

                    return Ok();
                }
                else
                {
                    return BadRequest("Usuario Invalido");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        [HttpPost]
        [Route("cancelDemo")]
        public async Task<IHttpActionResult> CancelDemo(int? DocEntry, string TypeEntryDocumentSap, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });
                if (DocEntry != null && userSAP != null && requestID > 0)
                {
                    if (TypeEntryDocumentSap == "PurchaseDeliveryNotes")
                    {
                        await _frozenProductionService.CancelPurchaseDeliveryNotesDemo(userSAP, DocEntry);
                    }
                    else
                    {
                        await _frozenProductionService.CancelInventoryGenEntriesDemo(userSAP, DocEntry);
                    }

                    return Ok();
                }
                else
                {
                    return BadRequest("Usuario Invalido");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }


        #region Obtener la lista de precios para subida a SAP
        [HttpPost]
        [Route("listpricessap")]
        public IHttpActionResult FrzReceptionFrozen_ListPriceSap(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzReceptionFrozen_ListPriceSap());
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

        #region Obtener los precios de SunExpert
        [HttpPost]
        [Route("listpricesSE")]
        public IHttpActionResult FrzRecepcionFrozen_LoadPrice(FrzPriceLoadFilter filter, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzRecepcionFrozen_LoadPrice(filter));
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



        #region Obtener el precio especifico mediante la lista de precios seleccionada
        [HttpPost]
        [Route("getprice")]
        public IHttpActionResult FrzReceptionFresh_GetPrice(FrzReceptionFreshPriceCESAP obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzReceptionFresh_GetPrice(obj));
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


        #region Guardar la subida a SAP y actualizar el estado de la recepcion
        [HttpPost]
        [Route("saveuploadsap")]
        public IHttpActionResult FrzReceptionFresh_SaveUploadSap(FrzReceptionFrozenUploadSap obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzReceptionFresh_SaveUploadSap(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }        

        #endregion


        #region buscar recepcion guardada a subir a SAP por id
        [HttpPost]
        [Route("searchbyid")]
        public IHttpActionResult FrzReceptionFrozenSap_SearchByRcfID(FrzReceptionFrozenUploadSapCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzReceptionFrozenSap_SearchByRcfID(obj));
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

        #region Obtener los kg por Calibres
        [HttpPost]
        [Route("getCaliber")]
        public IHttpActionResult FrzReceptionCaliberSap_S(FrzReceptionFrozenCaliberUploadSapCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzReceptionCaliberSap_S(obj));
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

        #region Eliminar los calibres
        [HttpPost]
        [Route("FrzReceptionCaliberSapUpdate")]
        public IHttpActionResult FrzReceptionCaliberSap_U(List<FrzReceptionFrozenCaliberUploadSap> obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzReceptionCaliberSap_U(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }

        #endregion

        #region Unir lotes de transferencia
        [HttpPost]
        [Route("savejoinlottransfer")]
        public IHttpActionResult FrzJoinLotTransferReception_I(FrzJoinLotTransferReceptionCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    try
                    {
                        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                        if (usrCurrent == requestID)
                        {
                            _frozenProductionService.FrzJoinLotTransferReception_I(obj);
                            return Ok();
                        }
                        else
                            return BadRequest("Credenciales Incorrectas");
                    }
                    catch (Exception ex)
                    {

                        return BadRequest(ex.GetBaseException().Message);
                    }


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


        #region Verificar Lote a SAP
        [HttpPost]
        [Route("verifLoadsap")]
        public IHttpActionResult FrzverifLoadsap([FromBody] FrzReceptionFrozenSapCE alb, int requestID)
        {
            try
            {
                if (alb != null && requestID > 0)
                {
                    _frozenProductionService.FrzverifLoadsap(alb);
                    return Ok();
                }
                else
                {
                    return BadRequest("Usuario Invalido");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion
    }
}