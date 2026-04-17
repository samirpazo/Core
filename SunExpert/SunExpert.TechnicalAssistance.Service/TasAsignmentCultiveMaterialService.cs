using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasAsigCultiveMaterial_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAsignmentCultiveMaterial_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }


        public TasAsignmentCultiveMaterial TasAsigCultiveMaterial_S(TasAsignmentCultiveMaterial obj)
        {
            TasAsignmentCultiveMaterial tacm = new TasAsignmentCultiveMaterial();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CultArcID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasAsignmentCultiveMaterial>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasAsignmentCultiveMaterial>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
                return tacm;
            }
        }

    }
}
