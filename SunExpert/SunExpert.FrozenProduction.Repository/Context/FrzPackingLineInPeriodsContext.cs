using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzPackingLineInPeriods_P(DataTableRequest dt)
        {
            FrzPackingLineInPeriods usr = dt.GetFilter<FrzPackingLineInPeriods>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingLineInPeriods_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            //, SqlHelper.SqlParameter("TehID", usr.TehID)
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzPackingLineInPeriodsCE> list = ObjContext.Translate<FrzPackingLineInPeriodsCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzPackingLineInPeriodsCE> FrzPackingLineInPeriods_L(FrzPackingLineInPeriods obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzPackingLineInPeriods_L"
                , SqlHelper.SqlParameter("PliID", obj.PliID));

            return ObjContext.Translate<FrzPackingLineInPeriodsCE>(reader).ToList();

        }

        public List<FrzCtnLinesProcessCE> getConditioningPeriods(FrzPackingLineInPeriods obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "getConditioningPeriods_List"
                , SqlHelper.SqlParameter("CecID", obj.CecID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();

        }
    }
}
