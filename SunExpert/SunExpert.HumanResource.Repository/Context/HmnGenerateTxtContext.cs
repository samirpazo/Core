using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnGenerateTxtCE> HmnGenerateTxt_L(HmnGenerateTxtCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "HmnGenerateTxt_L"
               , SqlHelper.SqlParameter("Search", filter.Search)
               , SqlHelper.SqlParameter("AgtBeginDate", filter.AgtBeginDate)
               , SqlHelper.SqlParameter("AgtEndDate", filter.AgtEndDate)
               , SqlHelper.SqlParameter("TypeOccupationalCategory", filter.TypeOccupationalCategory)
               , SqlHelper.SqlParameter("AgtStatus", filter.AgtStatus)
            );

            List<HmnGenerateTxtCE> list = ObjContext.Translate<HmnGenerateTxtCE>(reader).ToList();

            return list;
        }

        #region HmnGenerateTxt - Reporte
        public DataTable HmnGenerateTxt_R(DataTableRequest dt)
        {
            HmnGenerateTxtCE obj = dt.GetFilter<HmnGenerateTxtCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnGenerateTxt_R"
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AgtBeginDate", obj.AgtBeginDate)
                , SqlHelper.SqlParameter("AgtEndDate", obj.AgtEndDate)
                , SqlHelper.SqlParameter("TypeOccupationalCategory", obj.TypeOccupationalCategory)
                , SqlHelper.SqlParameter("AgtStatus", obj.AgtStatus)
               
            );

            DataTable rta = new DataTable();
            rta.Load(reader);
            return rta;
        }

        #endregion
    }
}
