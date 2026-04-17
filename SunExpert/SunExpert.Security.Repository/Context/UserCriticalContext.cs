using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Repository
{
    //internal class SecDesktopNotificationContext
    public partial class SecurityContext
    {
        public DataTableAdapter HmnAgreementCritical_P(DataTableRequest dt)
        {
            var ats = dt.GetFilter<HmnAgreementCriticalityCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAgreementCriticality_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCriticality", ats.TypeCriticality)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAgreementCriticalityCE> list = ObjContext.Translate<HmnAgreementCriticalityCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
