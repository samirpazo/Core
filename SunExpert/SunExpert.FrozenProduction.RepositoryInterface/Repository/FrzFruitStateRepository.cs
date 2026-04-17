using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        DataTableAdapter FrzFruitState_P(DataTableRequest dt);

        List<FrzFruitStateCE> FrzFruitState_L(int TypeCultive);


    }
}
