using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public TasInputOutputMaterial TasInputOutputMaterial_Save(TasInputOutputMaterial obj)
        {
            TasInputOutputMaterial tiom = new TasInputOutputMaterial();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.IomID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasInputOutputMaterial>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasInputOutputMaterial>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
                return tiom;
            }
        }


        public DataTableAdapter TasInputOutputMaterial_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasInputOutputMaterial_P(dt);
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
