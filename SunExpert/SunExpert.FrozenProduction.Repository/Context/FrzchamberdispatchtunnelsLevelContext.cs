using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{

    //internal class FrzchamberdispatchtunnelsLevelContext
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzchamberdispatchtunnelsLevel_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<FrzchamberdispatchtunnelsLevel>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzchamberdispatchtunnelsLevel_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("CdtID", filter.CdtID)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzchamberdispatchtunnelsLevelCE> list = ObjContext.Translate<FrzchamberdispatchtunnelsLevelCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
