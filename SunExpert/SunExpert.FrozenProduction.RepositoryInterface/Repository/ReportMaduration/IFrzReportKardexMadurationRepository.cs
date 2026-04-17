using SunExpert.FrozenProduction.Domain.Customize;
using System.Data;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTable FrzReportKardexMaduration(FrzReportKardexMadurationCE obj);


    }
}
