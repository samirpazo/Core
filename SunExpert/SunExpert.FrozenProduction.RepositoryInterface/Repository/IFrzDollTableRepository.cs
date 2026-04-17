using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {


        #region Obtener la lista de muñecos por mesa
        List<FrzDollTableCE> FrzDollTable_List(FrzDollTableFilter fil);
        #endregion




    }
}
