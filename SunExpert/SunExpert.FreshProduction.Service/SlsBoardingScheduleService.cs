using System;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter SlsBoardingSchedule_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.SlsBoardingSchedule_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public SlsBoardingSchedule SlsBoardingSchedule_S(SlsBoardingSchedule obj)
        {

            SlsBoardingSchedule bos = new SlsBoardingSchedule();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BosID != 0)
                    {
                        uow.FreshProductionRepository.Attach<SlsBoardingSchedule>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<SlsBoardingSchedule>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
                return bos;
            }

        }
        //public SlsBoarningScheduleCE SlsBoarningScheduleSaleOrder_List(string SaleOrder)
        //{
        //    using (IFreshProductionUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            return uow.FreshProductionRepository.SlsBoarningScheduleSaleOrder_List(SaleOrder);
        //        }
        //        catch (Exception ex)
        //        {

        //            throw ex;
        //        }
        //    }
        //}

        //public List<SlsBoarningScheduleCE> SlsBoarningScheduleSaleOrder_List(string BosOV)
        //{
        //    List<SlsBoarningScheduleCE> dta = new List<SlsBoarningScheduleCE>();
        //    using (IFreshProductionUoW uow = GetUoWInstance())
        //    {
        //        dta = uow.FreshProductionRepository.SlsBoarningScheduleSaleOrder_List(BosOV);
        //    }
        //    return dta;
        //}

        public SlsBoarningScheduleCE SlsBoarningScheduleSaleOrder_List(string BosOV)
        {
            SlsBoarningScheduleCE dta = new SlsBoarningScheduleCE();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.FreshProductionRepository.SlsBoarningScheduleSaleOrder_List(BosOV);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }



    }
}
