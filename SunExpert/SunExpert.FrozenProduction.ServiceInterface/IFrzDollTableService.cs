using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Guardar
        FrzDollTable FrzDollTable_Save(FrzDollTable obj);
        #endregion

        #region Obtener la lista de muñecos por mesa
        List<FrzDollTableCE> FrzDollTable_List(FrzDollTableFilter fil);
        #endregion








    }
}
