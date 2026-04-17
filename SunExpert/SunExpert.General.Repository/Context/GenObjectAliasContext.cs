using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        public DataTableAdapter GenObjectAlias_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "GenObjectAlias_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenObjectAliasCE> list = ObjContext.Translate<GenObjectAliasCE>(reader).ToList();
            return new DataTableAdapter(dt.draw, list, rt);
        }

        public GenObjectAlias GenObjectAlias_Get(int alsID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "GenObjectAlias_Get",
                SqlHelper.SqlParameter("AlsID", alsID)
            );
            return ObjContext.Translate<GenObjectAlias>(reader).FirstOrDefault();
        }

        public List<GenObjectAliasCE> GenObjectAlias_Tables(string search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "GenObjectAlias_Tables",
                SqlHelper.SqlParameter("Search", search ?? string.Empty)
            );
            return ObjContext.Translate<GenObjectAliasCE>(reader).ToList();
        }

        public List<GenObjectAliasCE> GenObjectAlias_Columns(string tableName, string search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "GenObjectAlias_Columns",
                SqlHelper.SqlParameter("TableName", tableName),
                SqlHelper.SqlParameter("Search", search ?? string.Empty)
            );
            return ObjContext.Translate<GenObjectAliasCE>(reader).ToList();
        }
    }
}
