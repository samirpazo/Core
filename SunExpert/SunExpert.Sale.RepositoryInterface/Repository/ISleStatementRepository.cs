using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    public partial interface ISaleRepository
    {
        DataTableAdapter SleStatement_P(DataTableRequest dtr);
    }
}
