using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {


        #region  Listar estado de maduración de tunnel
        List<FrzMaturationStateCE> FrzMaturationState_L();
        #endregion

        #region Obtener todos los Parihuelas dentro del Tunnel
        List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPallet_L(FrzMaturationTunnelPalletFilter obj);
        #endregion

        #region Obtener todos los movimientos de parihuela en tunneles
        List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPalletMovimients_L(FrzMaturationTunnelPalletFilter obj);
        #endregion

        #region Obtener datos de Parihuela para muestreo
        FrzMaturationTunnelPalletCE FrzMaturationTunnelPallet_Search(int LlpID);
        #endregion

        #region Obtener todos los Parihuelas dentro de camaras
        List<FrzMaturationChamberPalletCE> FrzMaturationChamberPallet_L(FrzMaturationChamberPalletCE obj);
        #endregion


        #region Maturation - Mantenimiento de Tunnel

        #region Paginado
        DataTableAdapter FrzMaturationTunnel_P(DataTableRequest obj);
        #endregion

        #endregion


        FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPallet_ReEntry(FrzMaturationTunnelPalletReEntry obj);

        List<FrzMaturationTunnelPalletReEntryCE> FrzMaturationTunnelPalletReEntry_L();

        List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPallet_EditWeight(FrzMaturationTunnelPalletCE obj);

        #region Pallets dentro de los destinos
        List<PalletsInTunnelCE> FrzMaturationTunnelPallet_PalletsInside();
        #endregion


        List<FrzMadurationKG_L> FrzMadurationKG_L(FrzMaturationTunnelPalletFilter obj);


        #region Asignar Datos en grupo a pallets en tunel
        void MaturationTunnelPallet_BeginProcessGroup(FrzMaturationTunnelPalletCE obj);
        #endregion


        #region Obtener todos los Parihuelas dentro de californiano
        List<FrzMaturationCalifornianPalletCE> FrzMaturationCalifornianPallet_L(FrzMaturationCalifornianPalletCE obj);
        #endregion
        #region mode table
        List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPalletTable_L(FrzMaturationTunnelPalletCE obj);
        List<FrzMaturationAmbientPalletCE> FrzMaturationAmbientPalletTable_L(FrzMaturationAmbientPalletCE obj);
        List<FrzMaturationCalifornianPalletCE> FrzMaturationCalifornianPalletTable_L(FrzMaturationCalifornianPalletCE obj);
        List<FrzMaturationChamberPalletCE> FrzMaturationChamberPalletTable_L(FrzMaturationChamberPalletCE obj);
        #endregion


        #region Obtener todos los Parihuelas dentro de ambiente
        List<FrzMaturationAmbientPalletCE> FrzMaturationAmbientPallet_L(FrzMaturationAmbientPalletCE obj);
        #endregion

        #region Cambiar la Hora de ingreso al tunel
        bool FrzMaturationPallet_changeHour(FrzMaturationPalletChangeHourCE obj);
        #endregion

        #region Buscar si el pallet ya esta ingresado
        int FrzMaturationPallet_VerificarEntry(FrzMaturationPalletVerifyEntryFilter obj);
        #endregion


        int FrzMaturationPallet_changeGroup(int TypeCustomerGroup, int flag, int id);
    }
}
