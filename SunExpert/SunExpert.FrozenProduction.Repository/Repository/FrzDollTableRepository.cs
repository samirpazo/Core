using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Obtener la lista de muñecos por mesa
        public List<FrzDollTableCE> FrzDollTable_List(FrzDollTableFilter fil)
        {
            return _DbContext.FrzDollTable_List(fil);
        }
        #endregion









    }
}
