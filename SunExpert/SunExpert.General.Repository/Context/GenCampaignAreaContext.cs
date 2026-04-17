using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region Paginado
        public DataTableAdapter GenCampaignArea_P(DataTableRequest dt)
        {
            GenCampaignAreaFilter filter = dt.GetFilter<GenCampaignAreaFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "GenCampaignArea_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeArea", filter.TypeArea)
                , SqlHelper.SqlParameter("IsAdmin", filter.IsAdmin)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenCampaignAreaCE> list = ObjContext.Translate<GenCampaignAreaCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }
        #endregion
    }
}
