using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasInputOutputMaterialDetail_P(DataTableRequest dt)
        {
            TasInputOutputMaterialDetailCE tiomd = dt.GetFilter<TasInputOutputMaterialDetailCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "TasInputOutputMaterialDetail_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("IomID", tiomd.IomID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasInputOutputMaterialDetailCE> list = ObjContext.Translate<TasInputOutputMaterialDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
    }
}
