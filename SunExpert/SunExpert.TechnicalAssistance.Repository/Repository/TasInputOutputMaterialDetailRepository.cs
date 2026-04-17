using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasInputOutputMaterialDetail
        public DataTableAdapter TasInputOutputMaterialDetail_P(DataTableRequest dt)
        {
            return _DbContext.TasInputOutputMaterialDetail_P(dt);
        }
        #endregion
    }
}
