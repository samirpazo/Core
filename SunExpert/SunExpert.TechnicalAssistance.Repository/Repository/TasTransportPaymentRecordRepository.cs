using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasTransportPaymentRecord_P(DataTableRequest dt)
        {
            return _DbContext.TasTransportPaymentRecord_P(dt);
        }
    }
}
