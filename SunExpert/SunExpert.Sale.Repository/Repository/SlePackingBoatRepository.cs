using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {

        public DataTableAdapter SlePackingBoat_P(DataTableRequest dt)
        {
            return _DbContext.SlePackingBoat_P(dt);
        }


        public SleDaysWeekCE SleDaysWeek_P(int Week)
        {
            return _DbContext.SleDaysWeek_P(Week);
        }

    }
}
