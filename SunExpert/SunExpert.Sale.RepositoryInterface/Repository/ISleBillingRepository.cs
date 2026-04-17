using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    public partial interface ISaleRepository
    {
        DataTableAdapter SleBilling_P(DataTableRequest dtr);
    }
}
