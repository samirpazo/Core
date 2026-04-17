using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        #region Obtener la lista de muñecos por mesa
        public List<FrzDollTableCE> FrzDollTable_List(FrzDollTableFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzDollTable_List"
                    , SqlHelper.SqlParameter("CttID", fil.CttID)
                    , SqlHelper.SqlParameter("ClpID", fil.ClpID)
                    , SqlHelper.SqlParameter("DtbStatus", fil.DtbStatus)
                    , SqlHelper.SqlParameter("SearchLine", fil.SearchLine)
                );

            List<FrzDollTableCE> list = ObjContext.Translate<FrzDollTableCE>(reader).ToList();

            return list;
        }
        #endregion










    }
}
