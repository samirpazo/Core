using SunExpert.Accounting.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.Accounting.ServiceInterface
{
    public partial interface IAccountingService
    {
        DataTableAdapter CntBudgetAgile_P(DataTableRequest dtr);
        CntBudgetAgile CntBudgetAgile_S(CntBudgetAgile obj);
    }
}
