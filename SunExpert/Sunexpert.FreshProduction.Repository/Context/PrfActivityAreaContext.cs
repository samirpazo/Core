using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter ActivityArea_P(DataTableRequest dt)
        {
            PrfActivityAreaCE usr = dt.GetFilter<PrfActivityAreaCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfActivityArea_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeArea", usr.TypeArea)
                , SqlHelper.SqlParameter("TypeShip", usr.TypeShip)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfActivityAreaCE> list = ObjContext.Translate<PrfActivityAreaCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<PrfActivityAreaCE> ActivityArea_List(byte TypeShip, int typearea)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfActivityArea_List"
                , SqlHelper.SqlParameter("typearea", typearea)
                , SqlHelper.SqlParameter("TypeShip", TypeShip));
            List<PrfActivityAreaCE> list = ObjContext.Translate<PrfActivityAreaCE>(reader).ToList();
            return list;
        }

    }
}

