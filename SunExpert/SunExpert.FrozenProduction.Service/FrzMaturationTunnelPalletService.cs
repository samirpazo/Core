using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.AspNet.SignalR.Client;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {


        #region Ingreso de Parihuela a Tunnel
        public FrzMaturationTunnelEntryPallet FrzMaturationTunnelEntry_Save(FrzMaturationTunnelEntryPallet obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MtpID == 0)
                    {
                        //Task task = Task.Run(() =>
                        //{
                        uow.FrozenProductionRepository.Add<FrzMaturationTunnelEntryPallet>(obj);
                        //});
                        //task.Wait();
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Attach<FrzMaturationTunnelEntryPallet>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                finally
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("FrozenEntryParihuelaIntunnel",
                        "frozenUpdateWaitingEntryParihuelaIntunnel"
                        );
                }
            }
            return obj;
        }
        #endregion

        #region Listar estado de maduracion de tunnel
        public List<FrzMaturationStateCE> FrzMaturationState_L()
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationState_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Obtener todos los Parihuelas dentro del Tunnel
        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPallet_L(FrzMaturationTunnelPalletFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationTunnelPallet_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Obtener todos los movimientos de parihuela en tunneles
        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPalletMovimients_L(FrzMaturationTunnelPalletFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationTunnelPalletMovimients_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Obtener datos de Parihuela para muestreo
        public FrzMaturationTunnelPalletCE FrzMaturationTunnelPallet_Search(int LlpID)
        {

            FrzMaturationTunnelPalletCE dta = new FrzMaturationTunnelPalletCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.FrozenProductionRepository.FrzMaturationTunnelPallet_Search(LlpID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return dta;
        }
        #endregion


        #region Ingreso de Parihuela a Camara
        public FrzMaturationChamberEntryPallet FrzMaturationChamberEntry_Save(FrzMaturationChamberEntryPallet obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.McpID == 0)
                    {
                        uow.FrozenProductionRepository.Add<FrzMaturationChamberEntryPallet>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Attach<FrzMaturationChamberEntryPallet>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                finally
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("FrozenEntryParihuelaIntunnel",
                        "frozenUpdateWaitingEntryParihuelaIntunnel"
                        );
                }
            }
            return obj;
        }
        #endregion

        #region Ingreso de Parihuela a Californiano
        public FrzMaturationCalifornianEntryPallet FrzMaturationCalifornianEntry_Save(FrzMaturationCalifornianEntryPallet obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.McpID == 0)
                    {
                        uow.FrozenProductionRepository.Add<FrzMaturationCalifornianEntryPallet>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Attach<FrzMaturationCalifornianEntryPallet>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                finally
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("FrozenEntryParihuelaIntunnel",
                        "frozenUpdateWaitingEntryParihuelaIntunnel"
                        );
                }
            }
            return obj;
        }
        #endregion

        #region Ingreso de Parihuela a Ambiente
        public FrzMaturationEnvironmentEntryPallet FrzMaturationEnvironmentEntry_Save(FrzMaturationEnvironmentEntryPallet obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MapID == 0)
                    {
                        uow.FrozenProductionRepository.Add<FrzMaturationEnvironmentEntryPallet>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Attach<FrzMaturationEnvironmentEntryPallet>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                finally
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("FrozenEntryParihuelaIntunnel",
                        "frozenUpdateWaitingEntryParihuelaIntunnel"
                        );
                }
            }
            return obj;
        }
        #endregion

        #region Obtener todos los Parihuelas dentro de Camaras
        public List<FrzMaturationChamberPalletCE> FrzMaturationChamberPallet_L(FrzMaturationChamberPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationChamberPallet_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Maturation


        #region Guardar
        public DataTableAdapter FrzMaturationTunnel_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzMaturationTunnel_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        #endregion




        #endregion


        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPallet_ReEntry(FrzMaturationTunnelPalletReEntry obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzMaturationTunnelPallet_ReEntry(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }


        public List<FrzMaturationTunnelPalletReEntryCE> FrzMaturationTunnelPalletReEntry_L()
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationTunnelPalletReEntry_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPallet_EditWeight(FrzMaturationTunnelPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationTunnelPallet_EditWeight(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        #region Pallets dentro de los destinos
        public List<PalletsInTunnelCE> FrzMaturationTunnelPallet_PalletsInside()
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationTunnelPallet_PalletsInside();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion



        #region maduration - List Cantidad de Kilos por Lote
        public List<FrzMadurationKG_L> FrzMadurationKG_L(FrzMaturationTunnelPalletFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMadurationKG_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Asignar Datos en grupo a pallets en tunel
        public void MaturationTunnelPallet_BeginProcessGroup(FrzMaturationTunnelPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.MaturationTunnelPallet_BeginProcessGroup(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Obtener todos los Parihuelas dentro de californiano
        public List<FrzMaturationCalifornianPalletCE> FrzMaturationCalifornianPallet_L(FrzMaturationCalifornianPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationCalifornianPallet_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        #region Pallet Tunnel mode Table 
        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPalletTable_L(FrzMaturationTunnelPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationTunnelPalletTable_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public List<FrzMaturationAmbientPalletCE> FrzMaturationAmbientPalletTable_L(FrzMaturationAmbientPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationAmbientPalletTable_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<FrzMaturationCalifornianPalletCE> FrzMaturationCalifornianPalletTable_L(FrzMaturationCalifornianPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationCalifornianPalletTable_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<FrzMaturationChamberPalletCE> FrzMaturationChamberPalletTable_L(FrzMaturationChamberPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationChamberPalletTable_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Obtener todos los Parihuelas dentro de ambiente
        public List<FrzMaturationAmbientPalletCE> FrzMaturationAmbientPallet_L(FrzMaturationAmbientPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationAmbientPallet_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Cambiar la Hora de ingreso  a maduracion
        public bool FrzMaturationPallet_changeHour(FrzMaturationPalletChangeHourCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationPallet_changeHour(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Buscar si el pallet ya esta ingresado
        public int FrzMaturationPallet_VerificarEntry(FrzMaturationPalletVerifyEntryFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationPallet_VerificarEntry(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region  
        public int FrzMaturationPallet_changeGroup(FrzMaturationPalletChangeGroupCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.List)
                    {
                        uow.FrozenProductionRepository.FrzMaturationPallet_changeGroup(obj.TypeCustomerGroup, obj.Flag, item);
                    }
                    return 0;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        #region Listar toneladas por dia
        public List<FrzTonsInDayCE> FrzTonsInDay_L(int PalletID, string pallet)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzTonsInDay_L(PalletID, pallet);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public FrzMaturationTunnelEntryPallet FrzMaturationTunnelChange_Save(FrzMaturationTunnelEntryPallet frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationTunnelChange_Save(frz);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public FrzMaturationChamberEntryPallet FrzMaturationChamberChange_Save(FrzMaturationChamberEntryPallet frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationChamberChange_Save(frz);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public FrzMaturationCalifornianEntryPallet FrzMaturationCalifornianChange_Save(FrzMaturationCalifornianEntryPallet frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationCalifornianChange_Save(frz);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public FrzMaturationEnvironmentEntryPallet FrzMaturationEnvironmentChange_Save(FrzMaturationEnvironmentEntryPallet frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzMaturationEnvironmentChange_Save(frz);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public FrzMaturationDateTime FrzMaturationDateTime_Save(FrzMaturationDateTime obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FdtID == 0)
                    {
                        uow.FrozenProductionRepository.Add<FrzMaturationDateTime>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Attach<FrzMaturationDateTime>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }
    }
}
