using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrintLabel_P(DataTableRequest dtr);

        DataTableAdapter ListPrintLabel_P(DataTableRequest dtr);
        PrfPrintLabel PrfPrintLabel_S(PrfPrintLabel obj);

        string PrfPrintLabel_PL(PrfPrintLabel obj);
    }
}