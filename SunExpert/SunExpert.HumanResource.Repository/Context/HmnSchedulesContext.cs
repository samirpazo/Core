using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;


namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region Paginacion
        public DataTableAdapter HmnSchedules_P(DataTableRequest dt)
        {

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnSchedules_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnSchedulesCE> list = ObjContext.Translate<HmnSchedulesCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #region Listar
        public List<HmnSchedules> HmnSchedules_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnSchedules_L");
            List<HmnSchedules> list = ObjContext.Translate<HmnSchedules>(reader).ToList();
            return list;
        }
        #endregion

        #region HmnSchedules_getDetailsByID
        public List<HmnScheduleDetailCE> HmnSchedules_getDetailsByID(int SdsID)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnSchedules_getDetailsByID", SqlHelper.SqlParameter("SdsID", SdsID));
            List<HmnScheduleDetailCE> list = ObjContext.Translate<HmnScheduleDetailCE>(reader).ToList();
            return list;
        }
        #endregion

        #region HmnSchedules_deleteDetailByID
        public bool HmnSchedules_deleteDetailByID(int SddID, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnSchedules_deleteDetailByID", SqlHelper.SqlParameter("SddID", SddID), SqlHelper.SqlParameter("UsrCreateID", requestID));
            return true;
        }
        #endregion
    }
}
