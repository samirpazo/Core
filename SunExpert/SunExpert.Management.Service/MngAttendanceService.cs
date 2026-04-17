using System;
using SunExpert.Management.Domain;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        #region  MngAttendance

        public MngAttendance MngAttendanceInsert(MngAttendance att, int usrCreate)
        {
            att.UsrCreateID = usrCreate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngAttendance>(att);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return att;
        }


        #endregion


    }
}
