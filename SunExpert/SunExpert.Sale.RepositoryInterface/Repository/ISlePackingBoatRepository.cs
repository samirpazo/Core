using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    public partial interface ISaleRepository
    {

        DataTableAdapter SlePackingBoat_P(DataTableRequest dt);

        SleDaysWeekCE SleDaysWeek_P(int Week);

    }
}
