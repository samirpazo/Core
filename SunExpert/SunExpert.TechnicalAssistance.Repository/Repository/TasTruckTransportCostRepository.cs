using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasTruckTransportCost_P(DataTableRequest dt)
        {
            return _DbContext.TasTruckTransportCost_P(dt);
        }
    }
}
