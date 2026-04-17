using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfMaintenanceGeneral_P(DataTableRequest dr);
        PrfMaintenanceGeneral PrfMaintenanceGeneral_Save(PrfMaintenanceGeneral obj);
    }
}
