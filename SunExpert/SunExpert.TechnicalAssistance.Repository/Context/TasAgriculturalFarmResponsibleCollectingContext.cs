using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasAgriculturalFarmResponsibleCollectingByPagination(DataTableRequest dt)
        {
            TasAgriculturalFarmResponsibleCollectingCE usr = dt.GetFilter<TasAgriculturalFarmResponsibleCollectingCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAgriculturalFarmResponsibleCollectingCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("FltID", usr.FltID)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasAgriculturalFarmResponsibleCollectingCE> list = ObjContext.Translate<TasAgriculturalFarmResponsibleCollectingCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        // public List<TasResponsibleCollectingHistory> ResponsibleCollectingHistory_List(int )

    }
}
