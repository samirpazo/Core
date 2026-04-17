using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        public DataTableAdapter GenServiceResponsability_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<GenServiceResponsability>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "GenServiceResponsability_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("PstID", filter.PstID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenServiceResponsabilityCE> list = ObjContext.Translate<GenServiceResponsabilityCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<GenServiceResponsability> GenServiceResponsability_L()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenServiceResponsability_L"
            );
            List<GenServiceResponsability> list = ObjContext.Translate<GenServiceResponsability>(reader).ToList();
            return list;

        }
    }
}
