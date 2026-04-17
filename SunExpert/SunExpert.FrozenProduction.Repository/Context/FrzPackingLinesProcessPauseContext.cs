using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        #region Listar el ulitmo estado de la linea
        public List<FrzPackingLinesProcessPauseCE> FrzPackingLinesProcessPause_LastPauseByLine(FrzPackingLinesProcessPauseCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzPackingLinesProcessPause_LastPauseByLine"
            , SqlHelper.SqlParameter("PliID", obj.PliID)
                );

            return ObjContext.Translate<FrzPackingLinesProcessPauseCE>(reader).ToList();
        }

        #endregion
    }
}
