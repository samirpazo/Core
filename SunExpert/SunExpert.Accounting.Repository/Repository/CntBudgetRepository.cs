using SunExpert.Accounting.Domain.Customize;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.Accounting.Repository
{
    public partial class AccountingRepository
    {
        public DataTableAdapter CntBudget_P(DataTableRequest dt)
        {
            return _DbContext.CntBudget_P(dt);
        }
        public List<CntBudgetDetailCE> CntBudgetDetail_L(CntBudgetDetailCE dr)
        {
            return _DbContext.CntBudgetDetail_L(dr);
        }
    }
}
