using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzMaturationAmbient_P(DataTableRequest dt)
        {
            FrzMaturationAmbientCE usr = dt.GetFilter<FrzMaturationAmbientCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzAmbientMaturation_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzMaturationAmbientCE> list = ObjContext.Translate<FrzMaturationAmbientCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzMaturationAmbientCE> FrzMaturationAmbient_L(FrzMaturationAmbientFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzAmbientMaturation_L",
                    SqlHelper.SqlParameter("MamID", obj.MamID),
                    SqlHelper.SqlParameter("Search", obj.Search)
                );

            List<FrzMaturationAmbientCE> list = ObjContext.Translate<FrzMaturationAmbientCE>(reader).ToList();

            return list;
        }

    }
}
