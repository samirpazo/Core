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
        public DataTableAdapter TasRawMaterialAnalysisDetail_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasRawMaterialAnalysisDetail_P(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public TasRawMaterialAnalysisDetail TasRawMaterialAnalysisDetail_S(TasRawMaterialAnalysisDetail obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RmnID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasRawMaterialAnalysisDetail>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasRawMaterialAnalysisDetail>(obj);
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
