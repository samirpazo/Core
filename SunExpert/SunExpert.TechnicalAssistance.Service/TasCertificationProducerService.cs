using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public void TasCertificationProducer_Save(List<TasCertificationProducer> obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                uow.TechnicalAssistanceRepository.Attach<TasCertificationProducer>(obj);
                uow.SaveChangesTransaction();
            }
            //TasCertificationProducer tcs = new TasCertificationProducer();

            //using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            //{
            //    try
            //    {
            //        if (obj.CpID != 0)
            //        {
            //            uow.TechnicalAssistanceRepository.Attach<TasCertificationProducer>(obj);
            //        }
            //        else
            //        {
            //            uow.TechnicalAssistanceRepository.Add<TasCertificationProducer>(obj);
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


        public DataTableAdapter TasCertificationProducer_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCertificationProducer_P(dt);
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
