using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.Accounting.ServiceInterface
{
    public partial interface IAccountingService
    {
        DataTableAdapter CntAccountingPeriod_P(DataTableRequest dtr);
        CntAccountingPeriodResponseCE CntAccountingPeriod_Save(CntAccountingPeriod obj);
    }
}
