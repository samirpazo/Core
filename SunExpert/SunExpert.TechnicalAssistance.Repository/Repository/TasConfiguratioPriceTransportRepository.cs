using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasConfigurationPriceTransport_P(DataTableRequest dt)
        {
            return _DbContext.TasConfigurationPriceTransport_P(dt);
        }

        public TasTransportGetPriceCE TasTransportGetPrice(TasTransportGetPriceFilter flt)
        {
            return _DbContext.TasTransportGetPrice(flt);
        }
    }
}
