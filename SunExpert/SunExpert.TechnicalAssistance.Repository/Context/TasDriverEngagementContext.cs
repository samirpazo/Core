using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        public DataTableAdapter TasDriverEngagement_P(DataTableRequest dt, int Parameter, int Status)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasDriverEngagementCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("Parameter", Parameter)
                , SqlHelper.SqlParameter("PrsStatus", Status)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenPersonCE> list = ObjContext.Translate<GenPersonCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


    }
}
