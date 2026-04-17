using System.Data;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTable FrzReportKardexMaduration(FrzReportKardexMadurationCE obj)
        {
            return _DbContext.FrzReportKardexMaduration(obj);
        }
    }
}
