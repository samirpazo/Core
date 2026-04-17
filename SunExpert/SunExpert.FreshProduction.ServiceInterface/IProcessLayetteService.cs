using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter ProcessLayetteP(DataTableRequest dtr);
        void ProcessLayetteS(PrfProcessLayette obj);

    }
}
