using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnGang_P(DataTableRequest dt)
        {

            Hmnquadrille filter = dt.GetFilter<Hmnquadrille>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "Hmnquadrille_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<Hmnquadrille> list = ObjContext.Translate<Hmnquadrille>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<Hmnquadrille> HmnGang_List(HmnquadrilleFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this,
            "HmnquadrilleList",
            SqlHelper.SqlParameter("SecStatus", obj.SecStatus),
            SqlHelper.SqlParameter("Search", obj.Search)
            );

            List<Hmnquadrille> list = ObjContext.Translate<Hmnquadrille>(reader).ToList();

            return list;
        }
    }
}
