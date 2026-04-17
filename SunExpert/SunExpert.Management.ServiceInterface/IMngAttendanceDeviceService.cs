using System.Collections.Generic;
using SunExpert.Management.Domain;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        #region MngAttendanceDevice
        List<MngAttendanceDeviceCE> MngAttendanceDeviceCEByList(MngAttendanceDeviceCE obj);
        #endregion
    }
}
