using System;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.UoW;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService
    {
        public int DghMenuDailyDetailSave(MenuDailyDetail obj, int usr)
        {


            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MddID == 0)
                    {
                        obj.UsrCreateID = usr;
                        uow.Add<MenuDailyDetail>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        obj.UsrUpdateID = usr;
                        uow.Attach<MenuDailyDetail>(obj);
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return obj.MddID;
        }
    }
}
