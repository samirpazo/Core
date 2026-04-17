using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        DataTableAdapter ConfigurationCost_P(DataTableRequest dt);
        SleConfigurationCost ConfigurationCost_S(SleConfigurationCost obj);

    }
}
