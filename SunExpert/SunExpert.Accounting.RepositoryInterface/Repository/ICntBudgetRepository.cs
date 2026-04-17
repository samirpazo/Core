using System.Collections.Generic;
using SunExpert.Accounting.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.Accounting.RepositoryInterface.Repository
{
    public partial interface IAccountingRepository
    {
        DataTableAdapter CntBudget_P(DataTableRequest dt);
        List<CntBudgetDetailCE> CntBudgetDetail_L(CntBudgetDetailCE dr);

    }
}
