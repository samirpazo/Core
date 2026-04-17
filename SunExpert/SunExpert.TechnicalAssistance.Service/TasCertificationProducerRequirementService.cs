using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        public TasCertificationProducerRequirement TasCertificationProducerRequirement_Save(TasCertificationProducerRequirement obj)
        {
            //using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            //{
            //    uow.TechnicalAssistanceRepository.Attach<TasCertificationProducerRequirement>(obj);
            //    uow.SaveChangesTransaction();
            //}
            TasCertificationProducerRequirement tcs = new TasCertificationProducerRequirement();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CprID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasCertificationProducerRequirement>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasCertificationProducerRequirement>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
                return tcs;
            }
        }


        public DataTableAdapter TasCertificationProducerRequirement_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCertificationProducerRequirement_P(dt);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }

        public List<TasCertificationProducerRequirementCE> TasCertificationProducerRequirement_List(int CpID)
        {
            List<TasCertificationProducerRequirementCE> list = new List<TasCertificationProducerRequirementCE>();

            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                list = ouw.TechnicalAssistanceRepository.TasCertificationProducerRequirement_List(CpID);
            }
            return list;
        }



    }
}
