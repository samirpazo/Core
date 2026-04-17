using System.Collections.Generic;
using System.Linq;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Repository
{
    public partial class DinningHallContext
    {
        public DataTableAdapter DghMenuDailyDetailPagination(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngMenuTypeCE_P"
               , SqlHelper.SqlParameter("Length", dtr.length)
               , SqlHelper.SqlParameter("Start", dtr.start)
               , SqlHelper.SqlParameter("Column", dtr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dtr.orderDir)
               , SqlHelper.SqlParameter("Search", dtr.searchText)
           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MenuDailyDetailCE> list = ObjContext.Translate<MenuDailyDetailCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
    }
}
