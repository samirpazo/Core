using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzPackingLinesInProcessCE> FrzPackingLinesInProcess_L(FrzPackingLinesInProcess fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
            , "FrzPackingLinesInProcess_L"
                , SqlHelper.SqlParameter("TrnID", fas.TrnID)
                , SqlHelper.SqlParameter("TypeCultive", fas.TypeCultive));

            var items = ObjContext.Translate<FrzPackingLinesInProcessCE>(reader).ToList();
            foreach (var item in items)
            {
                var result = getPeriodoActivo(item.PliID);

                if (result != null)
                {
                    item.Period = result;
                }
            }
            return items;
        }

        public FrzPackingLineInPeriodsCE getPeriodoActivo(int pliID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzPackingLinesPeriodoActivo",
                SqlHelper.SqlParameter("pliID", pliID));

            var item = ObjContext.Translate<FrzPackingLineInPeriodsCE>(reader).FirstOrDefault();

            return item;
        }
    }
}
