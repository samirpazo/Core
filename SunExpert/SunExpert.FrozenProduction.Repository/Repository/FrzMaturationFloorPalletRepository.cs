using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region paginar las parihuelas que ya salieron de camara, tunel, ambiente o californiano
        public DataTableAdapter FrzMaturationFloorPallet_P(DataTableRequest dtr)
        {
            return _DbContext.FrzMaturationFloorPallet_P(dtr);
        }
        #endregion
    }
}
