using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzCustomersMaturation_P(DataTableRequest dt)
        {
            FrzCustomersMaturationCE usr = dt.GetFilter<FrzCustomersMaturationCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCustomersMaturation_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzCustomersMaturationCE> list = ObjContext.Translate<FrzCustomersMaturationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzCustomersMaturationCE> FrzCustomersMaturation_L(FrzCustomersMaturationCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCustomersMaturation_L"
               , SqlHelper.SqlParameter("CumNombre", obj.CumNombre)
               );

            return ObjContext.Translate<FrzCustomersMaturationCE>(reader).ToList();
        }


        public List<FrzCustomersMaturationCE> ListClientMaturation(int spvId, string search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzCustomersMaturation_List",
                SqlHelper.SqlParameter("ID", spvId),
                    SqlHelper.SqlParameter("Search", search));

            List<FrzCustomersMaturationCE> list = ObjContext.Translate<FrzCustomersMaturationCE>(reader).ToList();

            return list;
        }
    }
}
