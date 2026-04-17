using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzPackingLinesOutProcessCE> getLinesOutProcces(FrzPackingLinesOutProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzPackingLinesOutProcess_List"
                , SqlHelper.SqlParameter("TrnID", obj.TrnID));

            return ObjContext.Translate<FrzPackingLinesOutProcessCE>(reader).ToList();

        }

        public DataTableAdapter FrzAssingBingToLine_P(DataTableRequest dt)
        {
            FrzAssingBingToLineOutProcessCE abb = dt.GetFilter<FrzAssingBingToLineOutProcessCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzAssingBingToLineOutProcess_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                , SqlHelper.SqlParameter("DateBegin", abb.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", abb.DateEnd));

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzAssingBingToLineOutProcessCE> list = ObjContext.Translate<FrzAssingBingToLineOutProcessCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
