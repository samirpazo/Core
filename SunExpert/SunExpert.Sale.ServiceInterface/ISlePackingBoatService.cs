using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {

        DataTableAdapter SlePackingBoat_P(DataTableRequest dtr);

        SleDaysWeekCE SleDaysWeek_P(int Week);

    }
}
