using System;
using System.Collections.Generic;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService : IDinningHallService
    {
        public DataTableAdapter MngMenuTypeByPagination(DataTableRequest dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.MngMenuTypePagination(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<MenuTypeCE> MngMenuTypeList()
        {


            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MngMenuTypeList();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public int MngMenuTypeSave(MenuType obj, int usr)
        {
            obj.UsrID = usr;

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MntID == 0)
                    {

                        uow.Add<MenuType>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        uow.Attach<MenuType>(obj);
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return obj.MntID;
        }
    }
}
