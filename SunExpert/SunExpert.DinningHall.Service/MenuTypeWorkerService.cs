using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService
    {
        public DataTableAdapter MenuTypeWorkerUnassignedPagination(DataTableRequest dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.MenuTypeWorkerUnassignedPagination(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public List<MngWorkerCE> HmnWorkerCE_L(MngWorkerCE filter)
        {
            List<MngWorkerCE> dta = new List<MngWorkerCE>();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.HmnWorkerCE_L(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public DataTableAdapter MenuTypeWorkerPagination(DataTableRequest dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.MenuTypeWorkerPagination(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public DataTable MenuTypeWorkerReport(DataTableRequest dtr)
        {
            DataTable dta = new DataTable();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.MenuTypeWorkerReport(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int MenuTypeWorkerSave(MenuTypeWorker obj, int usr)
        {


            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MnwID == 0)
                    {
                        obj.UsrCreateID = usr;
                        uow.Add<MenuTypeWorker>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        obj.UsrUpdateID = usr;
                        uow.Attach<MenuTypeWorker>(obj);
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return obj.MnwID;
        }
    }
}
