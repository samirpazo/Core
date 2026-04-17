using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        DataTableAdapter SleProjectionWeek_P(DataTableRequest dt);
        SleProjectionWeek SleProjectionWeek_Save(SleProjectionWeek obj);


    }
}
