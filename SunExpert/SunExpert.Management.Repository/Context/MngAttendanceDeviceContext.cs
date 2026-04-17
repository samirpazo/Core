using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        #region MngAttendanceDevice

        public List<MngAttendanceDeviceCE> MngAttendanceDeviceCEByList(MngAttendanceDeviceCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngAttendanceDeviceCE_List"
                , SqlHelper.SqlParameter("TypeDeviceBrand", obj.TypeDeviceBrand)
                , SqlHelper.SqlParameter("AtdStatus", obj.AtdStatus)
                , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
            );
            List<MngAttendanceDeviceCE> list = ObjContext.Translate<MngAttendanceDeviceCE>(reader).ToList();

            return list;
        }
        #endregion
    }
}
