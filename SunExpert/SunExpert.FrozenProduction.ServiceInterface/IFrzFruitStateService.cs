using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        DataTableAdapter FrzFruitState_P(DataTableRequest dr);

        List<FrzFruitStateCE> FrzFruitState_L(int TypeCultive);

        FrzFruitState FrzFruitState_Save(FrzFruitState obj);


    }
}
