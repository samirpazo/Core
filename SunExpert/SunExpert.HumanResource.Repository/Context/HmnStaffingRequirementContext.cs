using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region HmnStaffingRequirement Pagination
        public DataTableAdapter HmnStaffingRequirement_P(DataTableRequest dt)
        {
            HmnStaffingRequirementFilter filter = dt.GetFilter<HmnStaffingRequirementFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnStaffingRequirement_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("IsAdmin", filter.IsAdmin)
                    , SqlHelper.SqlParameter("UsrCreateID", filter.UsrCreateID)
                    , SqlHelper.SqlParameter("PstID", filter.PstID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            // TODO: Asegurarse que exista la clase List o usar la Entity base
            List<HmnStaffingRequirementCE> list = ObjContext.Translate<HmnStaffingRequirementCE>(reader).ToList();
            reader.NextResult();

            var projections = ObjContext.Translate<HmnWeeklyProjection>(reader).ToList();

            var dict = list.ToDictionary(x => x.ReqID);
            foreach (var proj in projections)
            {
                if (dict.TryGetValue(proj.ReqID, out var parent))
                {
                    parent.Projections.Add(proj);
                }
            }


            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region HmnStaffingRequirement List
        public List<HmnStaffingRequirementCE> HmnStaffingRequirement_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnStaffingRequirement_L");
            return ObjContext.Translate<HmnStaffingRequirementCE>(reader).ToList();
        }
        #endregion

        public HmnStaffingRequirementCE HmnStaffingRequirement_ByReqID(int ReqID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "HmnStaffingRequirement_ByReqID"
                , SqlHelper.SqlParameter("ReqID", ReqID)
                );
            return ObjContext.Translate<HmnStaffingRequirementCE>(reader).FirstOrDefault();
        }
    }
}