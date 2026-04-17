using System.Collections.Generic;
using System.Linq;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Repository
{
    public partial class DinningHallContext
    {
        public DataTableAdapter MngMenuTypeByPagination(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuTypeCE_P"
               , SqlHelper.SqlParameter("Length", dtr.length)
               , SqlHelper.SqlParameter("Start", dtr.start)
               , SqlHelper.SqlParameter("Column", dtr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dtr.orderDir)
               , SqlHelper.SqlParameter("Search", dtr.searchText)
           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MenuTypeCE> list = ObjContext.Translate<MenuTypeCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        public List<MenuTypeCE> MngMenuTypeList()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuType_L"
           );
            List<MenuTypeCE> list = ObjContext.Translate<MenuTypeCE>(reader).ToList();
            return list;
        }
    }

}

