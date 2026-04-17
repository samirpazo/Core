
using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.Accounting.RepositoryInterface.Repository
{
    public partial interface IAccountingRepository
    {
        DataTableAdapter CntAccountingPeriod_P(DataTableRequest dt);
        CntAccountingPeriodResponseCE CntAccountingPeriod_Save(CntAccountingPeriod obj);
    }
}
