using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.Accounting.Repository
{
    public partial class AccountingRepository
    {
        public DataTableAdapter CntAccountingPeriod_P(DataTableRequest dt)
        {
            return _DbContext.CntAccountingPeriod_P(dt);
        }

        public CntAccountingPeriodResponseCE CntAccountingPeriod_Save(CntAccountingPeriod obj)
        {
            return _DbContext.CntAccountingPeriod_Save(obj);
        }
    }
}
