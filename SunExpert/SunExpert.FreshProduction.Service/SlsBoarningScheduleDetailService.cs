using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter SlsBoarningScheduleDetail_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.SlsBoarningScheduleDetail_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public SlsBoarningScheduleDetail SlsBoarningScheduleDetail_S(SlsBoarningScheduleDetail obj)
        {

            SlsBoarningScheduleDetail bos = new SlsBoarningScheduleDetail();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BosID != 0)
                    {
                        uow.FreshProductionRepository.Attach<SlsBoarningScheduleDetail>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<SlsBoarningScheduleDetail>(obj);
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

        public List<SlsBoarningScheduleDetailCE> SlsBoarningScheduleDetail_List(int BosID)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.SlsBoarningScheduleDetail_List(BosID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
