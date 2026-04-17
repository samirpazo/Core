using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;


namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasArticleTypeVisitabyPagination(DataTableRequest dt)
        {
            TasArticleTypeVisitaCE usr = dt.GetFilter<TasArticleTypeVisitaCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasArticleTypeVisita_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("DedValue", usr.DedValue)
            //, SqlHelper.SqlParameter("IsPrimary", usr.IsPrimary)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasArticleTypeVisitaCE> list = ObjContext.Translate<TasArticleTypeVisitaCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<TasArticleTypeVisitaCE> TasArticleTypeVisita_List(string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasArticles_List"
               //, SqlHelper.SqlParameter("@Search", Search)
               );
            List<TasArticleTypeVisitaCE> list = ObjContext.Translate<TasArticleTypeVisitaCE>(reader).ToList();
            return list;
        }
        public List<TasArticleTypeVisitaCE> TasArticleTypeVisitavt_List(int DedID, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasArticleTypeVisita_List"
               , SqlHelper.SqlParameter("@ArtDescription", Search)
               , SqlHelper.SqlParameter("@DedValue", DedID)
               );
            List<TasArticleTypeVisitaCE> list = ObjContext.Translate<TasArticleTypeVisitaCE>(reader).ToList();
            return list;
        }
    }
}
