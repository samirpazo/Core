using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter SleDriverCommitment_P(DataTableRequest dtr)
        {
            return _DbContext.SleDriverCommitment_P(dtr);
        }
    }
}
