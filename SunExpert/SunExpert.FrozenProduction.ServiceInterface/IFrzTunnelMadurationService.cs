using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;


namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        #region Guardar
        FrzTunnelMaduration FrzMadurationTunnel_Save(FrzTunnelMaduration obj);

        #endregion

        #region Paginado
        DataTableAdapter FrzMadurationTunnel_P(DataTableRequest dr);
        #endregion

        #region Listar todos los tuneles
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



    }
}
