using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter PrfLayetteIncidence_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.PrfLayetteIncidence_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public PrfLayetteIncidence PrfLayetteIncidence_Save(PrfLayetteIncidence obj)
        {
            PrfLayetteIncidence agf = new PrfLayetteIncidence();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.LinID != 0)
                        uow.TechnicalAssistanceRepository.Attach<PrfLayetteIncidence>(obj);
                    else uow.TechnicalAssistanceRepository.Add<PrfLayetteIncidence>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }
    }
}
