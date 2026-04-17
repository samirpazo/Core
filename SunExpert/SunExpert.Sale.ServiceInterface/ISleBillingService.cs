using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        SleBilling SleBilling_S(SleBilling obj);
        DataTableAdapter SleBilling_P(DataTableRequest dtr);
    }
}
