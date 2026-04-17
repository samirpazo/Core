using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        #region  Listar estado de maduración de tunnel
        public List<FrzMaturationStateCE> FrzMaturationState_L()
        {
            return _DbContext.FrzMaturationState_L();
        }
        #endregion

        #region Obtener todos los Parihuelas dentro del Tunnel
        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPallet_L(FrzMaturationTunnelPalletFilter obj)
        {
            return _DbContext.FrzMaturationTunnelPallet_L(obj);
        }

        #endregion

        #region Obtener todos los movimientos de parihuela en tunneles
        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPalletMovimients_L(FrzMaturationTunnelPalletFilter obj)
        {
            return _DbContext.FrzMaturationTunnelPalletMovimients_L(obj);
        }

        #endregion

        #region Obtener datos de Parihuela para muestreo
        public FrzMaturationTunnelPalletCE FrzMaturationTunnelPallet_Search(int LlpID)
        {
            return _DbContext.FrzMaturationTunnelPallet_Search(LlpID);
        }
        #endregion

        #region Obtener todos los Parihuelas dentro de cámaras
        public List<FrzMaturationChamberPalletCE> FrzMaturationChamberPallet_L(FrzMaturationChamberPalletCE obj)
        {
            return _DbContext.FrzMaturationChamberPallet_L(obj);
        }

        #endregion

        #region Maturation - Mantenimiento de Tunnel

        #region Paginado

        public DataTableAdapter FrzMaturationTunnel_P(DataTableRequest obj)
        {
            return _DbContext.FrzMaturationTunnel_P(obj);
        }

        #endregion

        #endregion


        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPallet_ReEntry(FrzMaturationTunnelPalletReEntry obj)
        {
            return _DbContext.FrzMaturationTunnelPallet_ReEntry(obj);
        }


        public List<FrzMaturationTunnelPalletReEntryCE> FrzMaturationTunnelPalletReEntry_L()
        {
            return _DbContext.FrzMaturationTunnelPalletReEntry_L();
        }


        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPallet_EditWeight(FrzMaturationTunnelPalletCE obj)
        {
            return _DbContext.FrzMaturationTunnelPallet_EditWeight(obj);
        }

        #region Pallets dentro de los destinos
        public List<PalletsInTunnelCE> FrzMaturationTunnelPallet_PalletsInside()
        {
            return _DbContext.FrzMaturationTunnelPallet_PalletsInside();
        }
        #endregion


        #region maduration - List Cantidad de Kilos por Lote
        public List<FrzMadurationKG_L> FrzMadurationKG_L(FrzMaturationTunnelPalletFilter obj)
        {
            return _DbContext.FrzMadurationKG_L(obj);
        }
        #endregion


        #region Asignar Datos en grupo a pallets en tunel
        public void MaturationTunnelPallet_BeginProcessGroup(FrzMaturationTunnelPalletCE obj)
        {
            _DbContext.MaturationTunnelPallet_BeginProcessGroup(obj);
        }
        #endregion


        #region Obtener todos los Parihuelas dentro de californiano
        public List<FrzMaturationCalifornianPalletCE> FrzMaturationCalifornianPallet_L(FrzMaturationCalifornianPalletCE obj)
        {
            return _DbContext.FrzMaturationCalifornianPallet_L(obj);
        }

        #endregion

        #region Pallet Tunnel mode Table
        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPalletTable_L(FrzMaturationTunnelPalletCE obj)
        {
            return _DbContext.FrzMaturationTunnelPalletTable_L(obj);
        }
        public List<FrzMaturationAmbientPalletCE> FrzMaturationAmbientPalletTable_L(FrzMaturationAmbientPalletCE obj)
        {
            return _DbContext.FrzMaturationAmbientPalletTable_L(obj);
        }
        public List<FrzMaturationCalifornianPalletCE> FrzMaturationCalifornianPalletTable_L(FrzMaturationCalifornianPalletCE obj)
        {
            return _DbContext.FrzMaturationCalifornianPalletTable_L(obj);
        }
        public List<FrzMaturationChamberPalletCE> FrzMaturationChamberPalletTable_L(FrzMaturationChamberPalletCE obj)
        {
            return _DbContext.FrzMaturationChamberPalletTable_L(obj);
        }

        #endregion

        #region Obtener todos los Parihuelas dentro de ambiente
        public List<FrzMaturationAmbientPalletCE> FrzMaturationAmbientPallet_L(FrzMaturationAmbientPalletCE obj)
        {
            return _DbContext.FrzMaturationAmbientPallet_L(obj);
        }


        #endregion

        #region Cambiar la Hora de ingreso  a maduracion
        public bool FrzMaturationPallet_changeHour(FrzMaturationPalletChangeHourCE obj)
        {
            return _DbContext.FrzMaturationPallet_changeHour(obj);
        }
        #endregion


        #region Buscar si el pallet ya esta ingresado
        public int FrzMaturationPallet_VerificarEntry(FrzMaturationPalletVerifyEntryFilter obj)
        {
            return _DbContext.FrzMaturationPallet_VerificarEntry(obj);
        }
        #endregion


        public int FrzMaturationPallet_changeGroup(int TypeCustomerGroup, int flag, int id)
        {
            return _DbContext.FrzMaturationPallet_changeGroup(TypeCustomerGroup, flag, id);
        }
    }
}
