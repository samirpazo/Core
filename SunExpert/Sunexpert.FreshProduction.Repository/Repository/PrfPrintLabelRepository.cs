using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrintLabel_P(DataTableRequest dtr)
        {
            return _DbContext.PrintLabel_P(dtr);
        }

        public DataTableAdapter ListPrintLabel_P(DataTableRequest dtr)
        {
            return _DbContext.ListPrintLabel_P(dtr);
        }
    }
}
