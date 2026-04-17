using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        #region paginar las parihuelas que ya salieron de camara, tunel, ambiente o californiano
        DataTableAdapter FrzMaturationFloorPallet_P(DataTableRequest dtr);
        #endregion

    }
}
