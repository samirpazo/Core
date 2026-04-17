using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasInputOutputMaterial
        public DataTableAdapter TasInputOutputMaterial_P(DataTableRequest dt)
        {
            return _DbContext.TasInputOutputMaterial_P(dt);
        }
        #endregion
    }
}
