using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Accounting.Repository
{
    public partial class AccountingRepository
    {
        public DataTableAdapter CntBudgetAgile_P(DataTableRequest dt)
        {
            return _DbContext.CntBudgetAgile_P(dt);
        }
    }
}
