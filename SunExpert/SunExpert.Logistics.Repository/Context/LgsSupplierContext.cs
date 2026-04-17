using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        public DataTableAdapter LgsSupplier_PG(DataTableRequest dr)
        {
            LgsSupplierCE obj = dr.GetFilter<LgsSupplierCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsArticles_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsSupplierCE>(reader).ToList(), rt);

            return da;
        }
    }
}
