using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        DataTableAdapter SleProjectionWeekDetail_P(DataTableRequest dt);
        SleProjectionWeekDetail SleProjectionWeekDetail_Save(SleProjectionWeekDetail obj);
    }
}
