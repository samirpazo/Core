using SunExpert.Framework.Sql;
using System.Linq;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasReceptionTransfer_P(DataTableRequest dt)
        {
            TasReceptionTransferFilter flt = dt.GetFilter<TasReceptionTransferFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionTransfer_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("HvsID", flt.HvsID)
                , SqlHelper.SqlParameter("HvsIDs", flt.HvsIDs)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasReceptionTransferCE> list = ObjContext.Translate<TasReceptionTransferCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
