using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter SleProjectionWeekDetail_P(DataTableRequest dtr)
        {
            return _DbContext.SleProjectionWeekDetail_P(dtr);
        }
    }
}
