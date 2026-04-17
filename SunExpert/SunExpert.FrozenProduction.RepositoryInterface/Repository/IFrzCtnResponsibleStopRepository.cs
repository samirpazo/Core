using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzCtnResponsibleStop_P(DataTableRequest dt);

        List<FrzCtnResponsibleStopCE> FrzCtnResponsibleStop_L(FrzCtnResponsibleStopCE obj);
    }
}
