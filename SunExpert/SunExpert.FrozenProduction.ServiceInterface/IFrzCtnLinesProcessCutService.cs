using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Guardar corte


        //List<FrzCtnLinesProcessCut> FrzCtnLinesProcessCut_Save(List<FrzCtnLinesProcessCut> obj);



        List<FrzCtnLinesProcessCutCE> FrzCtnOutputWeihgtConditioned(FrzCtnLinesProcessCutCE obj);

        int FrzCtnLinesProcessCut_Save(List<FrzCtnLinesProcessCutCE> obj);

        #endregion
    }
}
