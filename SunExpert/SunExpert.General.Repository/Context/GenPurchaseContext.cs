using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {

        public DataTableAdapter GenPurchase_P(DataTableRequest dr)
        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "GenPurchase_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<GenPurchaseCE>(reader).ToList(), rt);
            return da;
        }
    }
}
