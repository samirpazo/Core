using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Management.Domain;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        public DataTableAdapter MngRoomReservation_P(DataTableRequest dt)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngRoomReservation_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public MngRoomReservation MngRoomReservation_Save(MngRoomReservation obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RsvID != 0)
                    {
                        uow.ManagementRepository.Attach<MngRoomReservation>(obj);
                    }
                    else
                    {
                        uow.ManagementRepository.Add<MngRoomReservation>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }

        public List<MngRoomReservationCE> MngRoomReservation_L(MngRoomReservationCE obj)
        {

            List<MngRoomReservationCE> list = new List<MngRoomReservationCE>();
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ManagementRepository.MngRoomReservation_L(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}
