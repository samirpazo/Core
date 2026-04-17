using SunExpert.Helper.Plugin;

namespace SunExpert.Accounting.RepositoryInterface.Repository
{
    public partial interface IAccountingRepository
    {
        DataTableAdapter CntBudgetAgile_P(DataTableRequest dt);
    }
}
