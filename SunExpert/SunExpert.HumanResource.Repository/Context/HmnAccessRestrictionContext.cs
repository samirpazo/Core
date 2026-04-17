using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnAccessRestriction_P(DataTableRequest dt)
        {
            // HmnAccessRestrictionCE filter = dt.GetFilter<HmnAccessRestrictionCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAccessRestriction_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)

           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAccessRestrictionCE> list = ObjContext.Translate<HmnAccessRestrictionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
