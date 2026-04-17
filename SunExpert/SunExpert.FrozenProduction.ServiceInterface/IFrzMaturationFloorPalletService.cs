using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        #region paginar las parihuelas que ya salieron de camara, tunel, ambiente o californiano
        DataTableAdapter FrzMaturationFloorPallet_P(DataTableRequest dtr);
        #endregion

    }
}
