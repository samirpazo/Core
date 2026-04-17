using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;


namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region Paginacion
        public DataTableAdapter HmnRemoteWork_P(DataTableRequest dt)
        {
            HmnRemoteWorkFilter filter = dt.GetFilter<HmnRemoteWorkFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnRemoteWork_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("RtwDate", filter.RtwDate)
                    , SqlHelper.SqlParameter("WkrID", filter.WkrID)
                    , SqlHelper.SqlParameter("NtpID", filter.NtpID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnRemoteWorkCE> list = ObjContext.Translate<HmnRemoteWorkCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Listar
        public List<HmnRemoteWork> HmnRemoteWork_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnRemoteWork_L");
            List<HmnRemoteWork> list = ObjContext.Translate<HmnRemoteWork>(reader).ToList();
            return list;
        }
        #endregion
    }
}
