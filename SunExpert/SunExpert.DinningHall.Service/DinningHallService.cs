using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Repository;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;
using System;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService : IDinningHallService
    {


        private IDinningHallUoW GetUoWInstance()
        {
            return new DinningHallUoW();
        }

        #region MealRate
        public DataTableAdapter MngMealRateList(MealRate dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.MngMealRateList(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int MngMealRateSave(MealRate obj, int usr)
        {


            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MlrID == 0)
                    {
                        obj.UsrCreateID = usr;
                        uow.Add<MealRate>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        obj.UsrUpdateID = usr;
                        uow.Attach<MealRate>(obj);
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj.MlrID;
        }
        public int MngMealTypeDetailSave(MealTypeDetail obj, int usr)
        {


            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MtdID == 0)
                    {
                        obj.UsrCreateID = usr;
                        uow.Add<MealTypeDetail>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        obj.UsrUpdateID = usr;
                        uow.Attach<MealTypeDetail>(obj);
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj.MtdID;
        }
        public DataTableAdapter MngMealTypeDetailList(MealTypeDetail dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.MngMealTypeDetailList(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }





        #endregion
    }
}
