using System;
using System.Collections.Generic;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService
    {
        public List<DghReservationNewPerson> DghReservationNewPerson_L()
        {
            try
            {
                List<DghReservationNewPerson> list = new List<DghReservationNewPerson>();
                using (IDinningHallUoW uow = GetUoWInstance())
                {
                    list = uow.DinningHallRepository.DghReservationNewPerson_L();
                    return list;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTableAdapter DghReservationNewPerson_P(DataTableRequest dtr)
        {
            try
            {
                using (IDinningHallUoW uow = GetUoWInstance())
                {
                    var answer = uow.DinningHallRepository.DghReservationNewPerson_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DghReservationNewPerson DghReservationNewPerson_S(DghReservationNewPerson obj)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RnpID != 0)
                    {
                        uow.DinningHallRepository.Attach<DghReservationNewPerson>(obj);
                    }
                    else
                    {
                        uow.DinningHallRepository.Add<DghReservationNewPerson>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
    }
}
