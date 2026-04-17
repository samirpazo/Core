using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzCtnDetailLinesProcess FrzCtnDetailLinesProcess_Save(FrzCtnDetailLinesProcess obj);

        FrzCtnDetailLinesProcessCE FrzCtnTablesByGroup(FrzCtnDetailLinesProcessCE obj);


        int FrzCtnTransferGroup_Upd(FrzCtnDetailLinesProcessCE obj);
    }
}
