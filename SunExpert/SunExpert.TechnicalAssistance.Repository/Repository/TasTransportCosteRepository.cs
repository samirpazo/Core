using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region Transport Config Coste

        #region Transport Config Coste - Paginated

        public DataTableAdapter TasTransportConfigCoste_P(DataTableRequest dt)
        {
            return _DbContext.TasTransportConfigCoste_P(dt);
        }

        #endregion

        #endregion
    }
}
