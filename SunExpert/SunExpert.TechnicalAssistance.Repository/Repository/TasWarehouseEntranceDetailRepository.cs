using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        #region TasWarehouseEntranceDetail
        public DataTableAdapter TasWarehouseEntranceDetail_P(DataTableRequest dt)
        {
            return _DbContext.TasWarehouseEntranceDetail_P(dt);
        }
        #endregion


    }
}
