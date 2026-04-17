using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzCtnResponsibleStop FrzCtnResponsibleStop_Save(FrzCtnResponsibleStop obj);

        DataTableAdapter FrzCtnResponsibleStop_P(DataTableRequest dr);

        List<FrzCtnResponsibleStopCE> FrzCtnResponsibleStop_L(FrzCtnResponsibleStopCE obj);
    }
}
