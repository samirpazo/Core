using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasRawMaterialAnalysis_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasRawMaterialAnalysis_P(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public TasRawMaterialAnalysis TasRawMaterialAnalysis_S(TasRawMaterialAnalysis obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RmnID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasRawMaterialAnalysis>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasRawMaterialAnalysis>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return obj;
            }
        }
    }
}
