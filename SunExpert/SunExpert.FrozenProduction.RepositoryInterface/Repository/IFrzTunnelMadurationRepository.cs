using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;
using DataTableRequest = SunExpert.Helper.Plugin.DataTableRequest;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        #region Tunnel Paginado
        DataTableAdapter FrzMadurationTunnel_P(DataTableRequest dr);
        #endregion


        #region Listra todos los túneles
        List<FrzTunnelMadurationCE> FrzTunnelMaturation_L(FrzTunnelMaturationFilter obj);
        #endregion


        #region Listar todos los cámaras
        List<FrzChamberMadurationCE> FrzChamberMaduration_L(FrzTunnelMaturationFilter obj);
        #endregion


        #region Listar todos los californianos
        List<FrzCalifornianMadurationCE> FrzCalifornianMaduration_L(FrzTunnelMaturationFilter obj);
        #endregion

        #region Listar todos los ambientes
        List<FrzEnvironmentMadurationCE> FrzEnvironmentMaduration_L(FrzTunnelMaturationFilter obj);
        #endregion

        #region Listar toneladas por dia
        List<FrzTonsInDayCE> FrzTonsInDay_L(int PalletID, string pallet);
        #endregion

        FrzMaturationTunnelEntryPallet FrzMaturationTunnelChange_Save(FrzMaturationTunnelEntryPallet frz);

        FrzMaturationChamberEntryPallet FrzMaturationChamberChange_Save(FrzMaturationChamberEntryPallet frz);

        FrzMaturationCalifornianEntryPallet FrzMaturationCalifornianChange_Save(FrzMaturationCalifornianEntryPallet frz);

        FrzMaturationEnvironmentEntryPallet FrzMaturationEnvironmentChange_Save(FrzMaturationEnvironmentEntryPallet frz);
    }
}
