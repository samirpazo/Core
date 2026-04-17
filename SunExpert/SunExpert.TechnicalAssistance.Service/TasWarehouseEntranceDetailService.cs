using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        public void TasWarehouseEntranceDetail_Save(List<TasWarehouseEntranceDetail> obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                uow.TechnicalAssistanceRepository.Attach<TasWarehouseEntranceDetail>(obj);
                uow.SaveChangesTransaction();
            }

            //TasWarehouseEntranceDetail tcs = new TasWarehouseEntranceDetail();

            //using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            //{
            //    try
            //    {
            //        if (obj.WreID != 0)
            //        {
            //            uow.TechnicalAssistanceRepository.Attach<TasWarehouseEntranceDetail>(obj);
            //        }
            //        else
            //        {
            //            uow.TechnicalAssistanceRepository.Add<TasWarehouseEntranceDetail>(obj);
            //        }
            //        uow.SaveChangesTransaction();
            //    }
            //    catch (Exception ex)
            //    {

            //        throw ex.GetBaseException();
            //    }
            //    return tcs;
            //}
        }

        public DataTableAdapter TasWarehouseEntranceDetail_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasWarehouseEntranceDetail_P(dt);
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
