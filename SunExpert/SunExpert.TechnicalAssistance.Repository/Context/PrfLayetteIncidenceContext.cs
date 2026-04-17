using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter PrfLayetteIncidenceByPagination(DataTableRequest dt)
        {
            PrfLayetteIncidenceCE usr = dt.GetFilter<PrfLayetteIncidenceCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLayetteIncidenceCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfLayetteIncidenceCE> list = ObjContext.Translate<PrfLayetteIncidenceCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        //public List<TasSector> Sector_List(string Search)
        //{

        //    var reader = SqlHelper.ExecuteDataReader(this,
        //        "TasSector_List",
        //        SqlHelper.SqlParameter("@Search", Search)
        //        );
        //    List<TasSector> list = ObjContext.Translate<TasSector>(reader).ToList();
        //    return list;
        //}


    }
}
