using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        SleStatement SleStatement_S(SleStatement obj);
        DataTableAdapter SleStatement_P(DataTableRequest dtr);
    }
}
