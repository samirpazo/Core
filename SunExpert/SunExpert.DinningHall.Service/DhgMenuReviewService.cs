using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService : IDinningHallService
    {
        public DhgMenuReview DhgMenuReview_Save(DhgMenuReview obj)
        {
            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MrwID != 0)
                    {
                        uow.DinningHallRepository.Attach<DhgMenuReview>(obj);
                    }
                    else
                    {
                        uow.DinningHallRepository.Add<DhgMenuReview>(obj);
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
    }
}
