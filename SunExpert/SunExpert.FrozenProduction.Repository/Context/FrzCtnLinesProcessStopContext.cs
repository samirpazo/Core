using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        #region Listar el ulitmo estado de la linea
        public FrzCtnLinesProcessStopCE FrzCtnLinesProcessStop_LastStopByLine(FrzCtnLinesProcessStopCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzCtnLinesProcessStop_LastStopByLine"
                    , SqlHelper.SqlParameter("ClpID", obj.ClpID)
                );

            return ObjContext.Translate<FrzCtnLinesProcessStopCE>(reader).FirstOrDefault();
        }
        #endregion
    }
}
