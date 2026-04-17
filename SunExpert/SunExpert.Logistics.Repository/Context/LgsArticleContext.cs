using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Filter;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        #region listado de artículos SAP
        public List<LgsArticleCE> LgsArticleSap_List(LgsArticleSapFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsArticleSap_List"
                , SqlHelper.SqlParameter("ArtCode", fil.ArtCode)
                , SqlHelper.SqlParameter("ArtDescription", fil.ArtDescription)
            );

            List<LgsArticleCE> list = ObjContext.Translate<LgsArticleCE>(reader).ToList();

            return list;
        }
        #endregion

        #region actualizar dias desbloqueo
        public int LgsArticleSap_UpdateDayUnlock(LgsArticleCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsArticleSap_UpdateDayUnlock"
                , SqlHelper.SqlParameter("ArtDayUnlock", obj.ArtDayUnlock)
                , SqlHelper.SqlParameter("ArtCode", obj.ArtCode)
            );

            int result = ObjContext.Translate<int>(reader).FirstOrDefault();

            return result;
        }
        #endregion

        public DataTableAdapter LgsArticles_P(DataTableRequest dr)
        {
            LgsArticleCE obj = dr.GetFilter<LgsArticleCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsArticles_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("ArtCode", obj.ArtCode)
               , SqlHelper.SqlParameter("ArtName", obj.ArtName)
               , SqlHelper.SqlParameter("WhsCode", obj.WhsCode)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsArticleCE>(reader).ToList(), rt);

            return da;
        }
        public DataTableAdapter LgsArticlesOutput_List(DataTableRequest dr)
        {
            LgsArticleOutputCE obj = dr.GetFilter<LgsArticleOutputCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsArticleOutput_L"
               , SqlHelper.SqlParameter("ArtCode", obj.ArtCode)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsArticleOutputCE>(reader).ToList(), rt);

            return da;
        }

        public DataTableAdapter LgsArticlesInput_List(DataTableRequest dr)
        {
            LgsArticleInputCE obj = dr.GetFilter<LgsArticleInputCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsArticleInput_L"
               , SqlHelper.SqlParameter("ArtCode", obj.ArtCode)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsArticleInputCE>(reader).ToList(), rt);

            return da;
        }
        public LgsArticleCE LgsArticleCE_Save(LgsArticleCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsArticle_U"
                , SqlHelper.SqlParameter("ArtCode", obj.ArtCode)
                , SqlHelper.SqlParameter("U_SYP_UBICAFISICA", obj.UserPhysicalLocation)
                , SqlHelper.SqlParameter("U_SYP_UBICACIONF", obj.LocPhysicalLocation)
            );
            return ObjContext.Translate<LgsArticleCE>(reader).FirstOrDefault();
        }
        // ENTITY 
        public List<LgsArticleCategoryCE> Lgs_article_category_search(LgsArticleCategoryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsArticleCategory_search"
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("ArcDescription", obj.ArcDescription)
            );
            return ObjContext.Translate<LgsArticleCategoryCE>(reader).ToList();
        }
        public DataTable LgsArticleReport(DataTableRequest dr)
        {
            LgsArticleCE obj = dr.GetFilter<LgsArticleCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsArticleCE_Report"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("ArtCode", obj.ArtCode)
               , SqlHelper.SqlParameter("ArtName", obj.ArtName)
               , SqlHelper.SqlParameter("WhsCode", obj.WhsCode)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
    }
}
