using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        public DataTableAdapter TasCertificationSchedule_P(DataTableRequest dt)
        {
            TasCertificationScheduleCE tcs = dt.GetFilter<TasCertificationScheduleCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "TasCertificationSchedule_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasCertificationScheduleCE> list = ObjContext.Translate<TasCertificationScheduleCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;

        }


        public void TasMassCertification(int CsID, int UsrCreateID)
        {
            SqlHelper.ExecuteSqlCommand(this,
               "TasMassCertification",
               SqlHelper.SqlParameter("CsID", CsID),
               SqlHelper.SqlParameter("UsrCreateID", UsrCreateID)
            );
        }


    }
}
