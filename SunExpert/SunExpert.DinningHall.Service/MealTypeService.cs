using System;
using System.Collections.Generic;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService
    {
        public DataTableAdapter MngMealTypeByPagination(DataTableRequest dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.MngMealTypePagination(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<MealTypeCE> MngMealTypeList()
        {
            List<MealTypeCE> dta = new List<MealTypeCE>();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.MngMealTypeList();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int MngMealTypeSave(MealType obj, int usr)
        {


            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MltID == 0)
                    {
                        obj.UsrCreateID = usr;
                        uow.Add<MealType>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        obj.UsrUpdateID = usr;
                        uow.Attach<MealType>(obj);
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return obj.MltID;
        }
    }
}
