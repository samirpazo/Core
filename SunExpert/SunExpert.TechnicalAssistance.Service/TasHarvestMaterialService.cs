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
        public DataTableAdapter TasHarvestMaterial_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasHarvestMaterial_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public TasHarvestMaterial TasHarvestMaterial_Save(TasHarvestMaterial obj)
        {
            TasHarvestMaterial thm = new TasHarvestMaterial();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.HmaID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasHarvestMaterial>(obj);
                    else
                        uow.TechnicalAssistanceRepository.Add<TasHarvestMaterial>(obj);
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return thm;
            }
        }
        public List<TasHarvestMaterialCE> HarvestMaterial_List(int DedValue)
        {
            try
            {
                List<TasHarvestMaterialCE> dta = new List<TasHarvestMaterialCE>();
                using (ITechnicalAssistanceUoW uow = GetUoWInstance())
                {
                    dta = uow.TechnicalAssistanceRepository.HarvestMaterial_List(DedValue);
                    return dta;
                }
            }
            catch (Exception ex)
            {

                throw ex.GetBaseException();
            }
        }
    }
}
