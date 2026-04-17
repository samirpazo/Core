using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasTruckTransportCost_P(DataTableRequest dt);



        TasTruckTransportCost TasTruckTransportCost_Save(TasTruckTransportCost obj);
    }
}
