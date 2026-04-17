using System.Collections.Generic;
using System.Linq;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Repository
{
    public partial class DinningHallContext
    {
        public List<MealTypeCE> MngMealTypeList()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealType_L"
           );
            List<MealTypeCE> list = ObjContext.Translate<MealTypeCE>(reader).ToList();
            return list;
        }
        public DataTableAdapter MngMealTypeByPagination(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealTypeCE_P"
               , SqlHelper.SqlParameter("Length", dtr.length)
               , SqlHelper.SqlParameter("Start", dtr.start)
               , SqlHelper.SqlParameter("Column", dtr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dtr.orderDir)
               , SqlHelper.SqlParameter("Search", dtr.searchText)
           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MealTypeCE> list = ObjContext.Translate<MealTypeCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
    }
}
