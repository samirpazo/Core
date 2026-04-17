using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasAsignmentCultiveMaterialByPagination(DataTableRequest dt)
        {
            TasAsignmentCultiveMaterialCE ascm = dt.GetFilter<TasAsignmentCultiveMaterialCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAsignmentCultiveMaterialCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("CultID", ascm.CultID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasAsignmentCultiveMaterialCE> list = ObjContext.Translate<TasAsignmentCultiveMaterialCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
