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
    [RoutePrefix("api/maturationtunnelpallet")]
    public class FrzMaturationTunnelPalletController : BaseApiController
    {

        #region Variables
        private IFrozenProductionService _frozenProductionService;
        #endregion

        #region Constructor

        public FrzMaturationTunnelPalletController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        #endregion

        #region Ingreso a Tunnel de Parihuela
        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzMaturationTunnelEntry_Save(FrzMaturationTunnelEntryPallet obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelEntry_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

        #region Listar estados de maduracion de tunnel

        [HttpPost]
        [Route("listStateMaturation")]
        public IHttpActionResult FrzMaturationState_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationState_L());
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


        #region Obtener todos los Parihuelas dentro del Tunnel
        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzMaturationTunnelPallet_L([FromBody] FrzMaturationTunnelPalletFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelPallet_L(obj));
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

        #region Obtener todos los movimientos de parihuela en tunneles
        [HttpPost]
        [Route("listMovimients")]
        public IHttpActionResult FrzMaturationTunnelPalletMovimients_L([FromBody] FrzMaturationTunnelPalletFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelPalletMovimients_L(obj));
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

        #region Obtener datos de Parihuela para muestreo
        [HttpPost]
        [Route("llp")]
        public IHttpActionResult FrzMaturationTunnelPallet_Search(int LlpID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelPallet_Search(LlpID));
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



        #region Ingreso a Camara de Parihuela
        [HttpPost]
        [Route("saveChamber")]
        public IHttpActionResult FrzMaturationChamberEntry_Save(FrzMaturationChamberEntryPallet obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationChamberEntry_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

        #region Obtener todos los Parihuelas dentro de Camaras
        [HttpPost]
        [Route("listChamber")]
        public IHttpActionResult FrzMaturationChamberPallet_L([FromBody] FrzMaturationChamberPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationChamberPallet_L(obj));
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



        #region Ingreso a Californiano de Parihuela
        [HttpPost]
        [Route("saveCalifornian")]
        public IHttpActionResult FrzMaturationCalifornianEntry_Save(FrzMaturationCalifornianEntryPallet obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationCalifornianEntry_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

        #region Ingreso a Ambiente de Parihuela
        [HttpPost]
        [Route("saveEnvironment")]
        public IHttpActionResult FrzMaturationEnvironmentEntry_Save(FrzMaturationEnvironmentEntryPallet obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationEnvironmentEntry_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion



        #region Tunnel

        #region Paginado
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzMaturationTunnel_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzMaturationTunnel_P(dtr);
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



        #endregion





        [HttpPost]
        [Route("reentry")]
        public IHttpActionResult FrzMaturationTunnelPallet_ReEntry(FrzMaturationTunnelPalletReEntry obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelPallet_ReEntry(obj));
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
        [Route("reentrylist")]
        public IHttpActionResult FrzMaturationTunnelPalletReEntry_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelPalletReEntry_L());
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
        [Route("editWeight")]
        public IHttpActionResult FrzLotProductionSelectionPallet_EditWeight(FrzMaturationTunnelPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelPallet_EditWeight(obj));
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


        #region Pallets dentro de los destinos
        [HttpPost]
        [Route("palletsinside")]
        public IHttpActionResult FrzMaturationTunnelPallet_PalletsInside(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelPallet_PalletsInside());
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

        #region MADURATION - List Cantidad de Kilos por Lote
        [HttpPost]
        [Route("GetKgMaduration")]
        public IHttpActionResult FrzMadurationKG_L([FromBody] FrzMaturationTunnelPalletFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzMadurationKG_L(obj));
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



        #region Asignar Datos en grupo a pallets en tunel
        [Route("beginprocessgroup")]
        public IHttpActionResult MaturationTunnelPallet_BeginProcessGroup(FrzMaturationTunnelPalletCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _frozenProductionService.MaturationTunnelPallet_BeginProcessGroup(obj);
                        return Ok();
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


        //#region Maduration Enter Tunel - Cargar Tunnel

        //[HttpPost]
        //[Route("getDoor")]
        //public IHttpActionResult PrWeighedByBatchDoor_L(int requestID)
        //{
        //    try
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
        //        if (usrCurrent == requestID)
        //        {
        //            List<PrfWeighedByBatchDoorCE> dta = _frozenProductionService.PrWeighedByBatchDoor_L(obj);
        //            return Ok(dta);
        //        }
        //        else
        //            return BadRequest("Credenciales Incorrectas");
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}
        //#endregion

        #region Pallet  mode Table
        [HttpPost]
        [Route("GetTunnelListTable")]
        public IHttpActionResult FrzMaturationTunnelPalletTable_L([FromBody] FrzMaturationTunnelPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelPalletTable_L(obj));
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
        [Route("GetAmbientListTable")]
        public IHttpActionResult FrzMaturationAmbientPalletTable_L([FromBody] FrzMaturationAmbientPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationAmbientPalletTable_L(obj));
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
        [Route("GetCalifornianListTable")]
        public IHttpActionResult FrzMaturationCalifornianPalletTable_L([FromBody] FrzMaturationCalifornianPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationCalifornianPalletTable_L(obj));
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
        [Route("GetChamberListTable")]
        public IHttpActionResult FrzMaturationChamberPalletTable_L([FromBody] FrzMaturationChamberPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationChamberPalletTable_L(obj));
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


        #region Obtener todos los Parihuelas dentro de californiano
        [HttpPost]
        [Route("palletinsidecalifornian")]
        public IHttpActionResult FrzMaturationCalifornianPallet_L([FromBody] FrzMaturationCalifornianPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationCalifornianPallet_L(obj));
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


        #region Obtener todos los Parihuelas dentro de californiano
        [HttpPost]
        [Route("palletinsideambient")]
        public IHttpActionResult FrzMaturationAmbientPallet_L([FromBody] FrzMaturationAmbientPalletCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationAmbientPallet_L(obj));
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

        #region Obtener todos los Parihuelas dentro del Tunnel
        [HttpPost]
        [Route("changeHour")]
        public IHttpActionResult FrzMaturationPallet_changeHour([FromBody] FrzMaturationPalletChangeHourCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationPallet_changeHour(obj));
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


        #region Buscar si el pallet ya esta ingresado
        [HttpPost]
        [Route("verificarentry")]
        public IHttpActionResult FrzMaturationPallet_VerificarEntry(FrzMaturationPalletVerifyEntryFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationPallet_VerificarEntry(obj));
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


        #region  change group
        [HttpPost]
        [Route("ChangeCustomerGroup")]
        public IHttpActionResult FrzMaturationPallet_changeGroup(FrzMaturationPalletChangeGroupCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationPallet_changeGroup(obj));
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


        #region Listar toneladas por dia 

        [HttpPost]
        [Route("tonsinDay")]
        public IHttpActionResult FrzTonsInDay_L(FrzTunnelMaturationFilter obj, int PalletID, string pallet, int requestID)
        {
            if (obj != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_frozenProductionService.FrzTonsInDay_L(PalletID, pallet));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }

        #endregion

        #region Ingreso 
        [HttpPost]
        [Route("savechangetunnel")]
        public IHttpActionResult FrzMaturationTunnelChange_Save(FrzMaturationTunnelEntryPallet obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationTunnelChange_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        #region Ingreso 
        [HttpPost]
        [Route("savechangechamber")]
        public IHttpActionResult FrzMaturationChamberChange_Save(FrzMaturationChamberEntryPallet obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationChamberChange_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

        #region Ingreso 
        [HttpPost]
        [Route("savechangecalifornian")]
        public IHttpActionResult FrzMaturationCalifornianChange_Save(FrzMaturationCalifornianEntryPallet obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationCalifornianChange_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

        #region Ingreso 
        [HttpPost]
        [Route("savechangeenvironment")]
        public IHttpActionResult FrzMaturationEnvironmentChange_Save(FrzMaturationEnvironmentEntryPallet obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationEnvironmentChange_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

        #region Ingreso 
        [HttpPost]
        [Route("savetimedate")]
        public IHttpActionResult FrzMaturationDateTime_Save(FrzMaturationDateTime obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzMaturationDateTime_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion
    }
}
