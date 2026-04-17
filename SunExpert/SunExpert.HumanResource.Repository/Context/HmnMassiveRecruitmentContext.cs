using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region HmnMassiveRecruitment Pagination
        public DataTableAdapter HmnMassiveRecruitment_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnMassiveRecruitment_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnMassiveRecruitmentCE> list = ObjContext.Translate<HmnMassiveRecruitmentCE>(reader).ToList();
            return new DataTableAdapter(dt.draw, list, rt);
        }
        #endregion

        #region HmnMassiveRecruitment Get by UUID
        public HmnMassiveRecruitmentCE HmnMassiveRecruitment_ByUUID(string UUID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnMassiveRecruitment_ByUUID"
                , SqlHelper.SqlParameter("MrcUUID", UUID)
            );
            return ObjContext.Translate<HmnMassiveRecruitmentCE>(reader).FirstOrDefault();
        }
        #endregion

        #region HmnMassiveRecruitment Get Available Positions
        public List<GenPositionCE> HmnMassiveRecruitment_GetAvailablePositions(int CmpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnMassiveRecruitment_GetAvailablePositions"
                , SqlHelper.SqlParameter("CmpID", CmpID)
            );
            List<GenPositionCE> result =  ObjContext.Translate<GenPositionCE>(reader).ToList();
            return result;
        }
        #endregion
    }
}
