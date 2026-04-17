using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrintLabel_P(DataTableRequest dtr);

        DataTableAdapter ListPrintLabel_P(DataTableRequest dtr);
    }
}