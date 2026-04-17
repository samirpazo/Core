using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasApprovedProviders_P(DataTableRequest dt)
        {
            TasApprovedProvidersCE usr = dt.GetFilter<TasApprovedProvidersCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasApprovedProviders_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

               , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasApprovedProvidersCE> list = ObjContext.Translate<TasApprovedProvidersCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public DataTable TasApprovedProviders_Report(TasApprovedProvidersCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "TasApprovedProviders_Report"
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
               , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)

           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
    }
}
