using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {//sdd

        //CABIO
        public DataTableAdapter LgsQuote_P(DataTableRequest dr)
        {
            LgsQuoteCE obj = dr.GetFilter<LgsQuoteCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsQuote_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("BeginDate", obj.QuoBeginDate)
               , SqlHelper.SqlParameter("EndDate", obj.QuoEndDate)
                  , SqlHelper.SqlParameter("SupCode", obj.SupCode)
                  , SqlHelper.SqlParameter("GrqID", obj.GrqID)
                    , SqlHelper.SqlParameter("QuoStatus", obj.QuoStatus)
                     , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsQuoteCE>(reader).ToList(), rt);

            return da;
        }
        public LgsQuoteCE LgsQuote_S(DataTableRequest dr)
        {
            LgsQuoteCE obj = dr.GetFilter<LgsQuoteCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsQuote_S"
               , SqlHelper.SqlParameter("QuoID", obj.QuoID)
           );

            LgsQuoteCE da = ObjContext.Translate<LgsQuoteCE>(reader).FirstOrDefault();
            reader.NextResult();
            da.details = ObjContext.Translate<LgsQuoteDetailCE>(reader).ToList();
            return da;
        }

    }
}
