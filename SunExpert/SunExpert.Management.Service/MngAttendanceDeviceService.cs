using System;
using System.Collections.Generic;
using SunExpert.Management.Domain;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {

        #region MngAttendanceDevice

        public List<MngAttendanceDeviceCE> MngAttendanceDeviceCEByList(MngAttendanceDeviceCE obj)
        {
            List<MngAttendanceDeviceCE> list;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ManagementRepository.MngAttendanceDeviceCEByList(obj);

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

    }
}
