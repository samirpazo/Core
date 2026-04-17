using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasListSuppliesbyPagination(DataTableRequest dt)
        {
            TasListSuppliesCE usr = dt.GetFilter<TasListSuppliesCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasListSuppliesCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasListSuppliesCE> list = ObjContext.Translate<TasListSuppliesCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public DataTableAdapter TasListSupplieDetail_P(DataTableRequest dt)
        {
            TasListSuppliesCE usr = dt.GetFilter<TasListSuppliesCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasListSupplieDetailCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("LsID", usr.LsID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasListSupplieDetailCE> list = ObjContext.Translate<TasListSupplieDetailCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<TasOriginSupplies> TasOriginSupplies_List(int DedId, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasOriginSupplies_List",
                SqlHelper.SqlParameter("@DedId", DedId),
                SqlHelper.SqlParameter("@OsDescription", Search));
            List<TasOriginSupplies> list = ObjContext.Translate<TasOriginSupplies>(reader).ToList();
            return list;
        }

        public List<TasPlagueCultiveCE> TasPlagueCultive_List(int PlId, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasPlague_List",
                SqlHelper.SqlParameter("@TypeCultive", PlId),
                SqlHelper.SqlParameter("@PlDescription", Search));
            List<TasPlagueCultiveCE> list = ObjContext.Translate<TasPlagueCultiveCE>(reader).ToList();
            return list;
        }

        public List<TasListSuppliesCE> TasListSuplierSupervisor_search(int PlId, byte TypeCultive, string search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasListPlagueSupervisor_Search",
                SqlHelper.SqlParameter("@PlId", PlId),
                 SqlHelper.SqlParameter("@TypeCultive", TypeCultive),
                 SqlHelper.SqlParameter("@search", search)
                );
            List<TasListSuppliesCE> list = ObjContext.Translate<TasListSuppliesCE>(reader).ToList();
            return list;
        }


    }
}
