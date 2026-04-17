using SunExpert.Management.Domain;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        #region MngAttendance

        MngAttendance MngAttendanceInsert(MngAttendance ins, int usrCreate);

        #endregion


    }
}
