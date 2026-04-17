using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region Paginado de transbordos
        public DataTableAdapter TasTransferTruck_P(DataTableRequest dt)
        {
            return _DbContext.TasTransferTruck_P(dt);
        }
        #endregion
    }
}
