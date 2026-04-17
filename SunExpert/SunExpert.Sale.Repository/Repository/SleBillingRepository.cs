using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter SleBilling_P(DataTableRequest dtr)
        {
            return _DbContext.SleBilling_P(dtr);
        }
    }
}
