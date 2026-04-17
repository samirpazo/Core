using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {

        public DataTableAdapter GenProfession_P(DataTableRequest dr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenProfession_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<GenProfessionCE>(reader).ToList(), rt);
            return da;
        }

        public List<GenProfession> GenProfessionList(GenProfessionFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this,
            "GenProfessionList",
            SqlHelper.SqlParameter("prnStatus", obj.prnStatus),
            SqlHelper.SqlParameter("Search", obj.Search)
            );
            List<GenProfession> list = ObjContext.Translate<GenProfession>(reader).ToList();
            return list;

        }
    }
}