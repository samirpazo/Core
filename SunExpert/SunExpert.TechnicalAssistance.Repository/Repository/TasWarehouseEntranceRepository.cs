using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        #region TasWarehouseEntrance
        public DataTableAdapter TasWarehouseEntrance_P(DataTableRequest dt)
        {
            return _DbContext.TasWarehouseEntrance_P(dt);
        }
        #endregion


    }
}
