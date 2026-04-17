using Sunexpert.FreshProduction.Domain.Entity.Maintenance;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter MaintenanceZonLocation_P(DataTableRequest dr);
        MaintenanceZonLocation MaintenanceZonLocation_Save(MaintenanceZonLocation obj);
    }
}
