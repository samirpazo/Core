using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasTransportPaymentRecord_P(DataTableRequest dtr)
        {
            TasTransportPaymentRecordFilter flt = dtr.GetFilter<TasTransportPaymentRecordFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPaymentRecord_P"
                , SqlHelper.SqlParameter("Length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", dtr.searchText)
                , SqlHelper.SqlParameter("LocalityID", flt.LocalityID)
                , SqlHelper.SqlParameter("PymZoneID", flt.PymZoneID)
                 , SqlHelper.SqlParameter("DateBegin", flt.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", flt.DateEnd)
                , SqlHelper.SqlParameter("PymYear", flt.PymYear)
                , SqlHelper.SqlParameter("PymWeek", flt.PymWeek)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasTransportPaymentRecordCE> list = ObjContext.Translate<TasTransportPaymentRecordCE>(reader).ToList(); ;

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
    }
}
