using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter SleProjectionWeek_P(DataTableRequest dtr)
        {
            return _DbContext.SleProjectionWeek_P(dtr);
        }

    }
}