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
        public DataTableAdapter FrzLinesPackingOut_P(DataTableRequest dt)
        {
            FrzLinesPackingOut usr = dt.GetFilter<FrzLinesPackingOut>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingLinesOut_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzLinesPackingOutCE> list = ObjContext.Translate<FrzLinesPackingOutCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzLinesPackingOutCE> FrzLinesPackingOut_L(FrzLinesPackingOut fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLinesPackingOut_L");

            List<FrzLinesPackingOutCE> list = ObjContext.Translate<FrzLinesPackingOutCE>(reader).ToList();
            return list;
        }
    }
}
