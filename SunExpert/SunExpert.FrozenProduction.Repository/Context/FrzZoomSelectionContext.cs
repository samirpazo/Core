using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FzsZoomSelectionByPagination(DataTableRequest dt)
        {
            FrzZoomSelectionCE usr = dt.GetFilter<FrzZoomSelectionCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzZoomSelection_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzZoomSelectionCE> list = ObjContext.Translate<FrzZoomSelectionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzZoomSelectionCE> FzzZoomSelection_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzZoomSelection_L"
                );

            List<FrzZoomSelectionCE> list = ObjContext.Translate<FrzZoomSelectionCE>(reader).ToList();

            return list;
        }

    }
}
