using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        public DataTableAdapter TasAdvanceProducerDetail_P(DataTableRequest dt, int AdpID)
        {
            //TasAdvanceProducerCE filters = dt.GetFilter<TasAdvanceProducerCE>();

            using (var reader = SqlHelper.ExecuteDataReader(this
                , "TasAdvanceProducerDetail_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AdpID", AdpID)
            ))
            {
                int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
                reader.NextResult();

                List<TasAdvanceProducerDetailCE> list = ObjContext.Translate<TasAdvanceProducerDetailCE>(reader).ToList();

                DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
                return dta;
            }
        }
    }
}
