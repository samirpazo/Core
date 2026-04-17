using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Context

{
    public partial class LogisticsContext
    {
        public DataTableAdapter LgsArticleCategoryByPagination(DataTableRequest dt)
        {
            LgsArticleCategoryCE usr = dt.GetFilter<LgsArticleCategoryCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsArticleCategory_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<LgsArticleCategoryCE> list = ObjContext.Translate<LgsArticleCategoryCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<LgsArticleCategory> LgsArticleCategory_L(string Search)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                "LgsArticleCategory_L",
                SqlHelper.SqlParameter("@Search", Search)
                );
            List<LgsArticleCategory> list = ObjContext.Translate<LgsArticleCategory>(reader).ToList();
            return list;
        }
    }
}
