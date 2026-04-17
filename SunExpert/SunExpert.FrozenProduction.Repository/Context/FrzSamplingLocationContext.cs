using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        //FrzSamplingLocation
        public DataTableAdapter FrzSamplingLocation_P(DataTableRequest dt)
        {

            FrzSamplingLocationCE usr = dt.GetFilter<FrzSamplingLocationCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzSamplingLocation_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzSamplingLocationCE> list = ObjContext.Translate<FrzSamplingLocationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzSamplingLocationCE> FrzSamplingLocation_L(FrzSamplingLocationCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzSamplingLocation_L",
                    SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            List<FrzSamplingLocationCE> list = ObjContext.Translate<FrzSamplingLocationCE>(reader).ToList();

            return list;
        }
    }
}
