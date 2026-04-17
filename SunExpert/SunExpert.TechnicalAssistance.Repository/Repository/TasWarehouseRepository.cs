using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasWarehouse
        public DataTableAdapter TasWarehouse_P(DataTableRequest dt)
        {
            return _DbContext.TasWarehouse_P(dt);
        }
        #endregion
    }
}
