using System.Data;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTable FrzReportKardexMaduration(FrzReportKardexMadurationCE obj);
    }
}
