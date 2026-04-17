using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter SleStatement_P(DataTableRequest dtr)
        {
            return _DbContext.SleStatement_P(dtr);
        }
    }
}
