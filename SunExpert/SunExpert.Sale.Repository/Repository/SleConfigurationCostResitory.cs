using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter ConfigurationCost_P(DataTableRequest dtr)
        {
            return _DbContext.ConfigurationCost_P(dtr);
        }
    }
}
