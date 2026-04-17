using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Tunnel Paginado
        public DataTableAdapter FrzMadurationTunnel_P(DataTableRequest obj)
        {
            return _DbContext.FrzMadurationTunnel_P(obj);
        }

        #endregion

        #region Tunnel  - Listar TOdos

        public List<FrzTunnelMadurationCE> FrzTunnelMaturation_L(FrzTunnelMaturationFilter obj)
        {
            return _DbContext.FrzTunnelMaturation_L(obj);
        }

        #endregion


        #region Listar todas las camaras

        public List<FrzChamberMadurationCE> FrzChamberMaduration_L(FrzTunnelMaturationFilter obj)
        {
            return _DbContext.FrzChamberMaduration_L(obj);
        }

        #endregion

        #region Listar todas las californianos

        public List<FrzCalifornianMadurationCE> FrzCalifornianMaduration_L(FrzTunnelMaturationFilter obj)
        {
            return _DbContext.FrzCalifornianMaduration_L(obj);
        }

        #endregion

        #region Listar todas las ambientes

        public List<FrzEnvironmentMadurationCE> FrzEnvironmentMaduration_L(FrzTunnelMaturationFilter obj)
        {
            return _DbContext.FrzEnvironmentMaduration_L(obj);
        }

        #endregion

        #region Listar toneladas por dia

        public List<FrzTonsInDayCE> FrzTonsInDay_L(int PalletID, string pallet)
        {
            return _DbContext.FrzTonsInDay_L(PalletID, pallet);
        }

        #endregion

        public FrzMaturationTunnelEntryPallet FrzMaturationTunnelChange_Save(FrzMaturationTunnelEntryPallet frz)
        {
            return _DbContext.FrzMaturationTunnelChange_Save(frz);
        }

        public FrzMaturationChamberEntryPallet FrzMaturationChamberChange_Save(FrzMaturationChamberEntryPallet frz)
        {
            return _DbContext.FrzMaturationChamberChange_Save(frz);
        }

        public FrzMaturationCalifornianEntryPallet FrzMaturationCalifornianChange_Save(FrzMaturationCalifornianEntryPallet frz)
        {
            return _DbContext.FrzMaturationCalifornianChange_Save(frz);
        }

        public FrzMaturationEnvironmentEntryPallet FrzMaturationEnvironmentChange_Save(FrzMaturationEnvironmentEntryPallet frz)
        {
            return _DbContext.FrzMaturationEnvironmentChange_Save(frz);
        }

    }
}
