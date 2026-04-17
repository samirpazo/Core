using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasParamTypeMaterial_P(DataTableRequest dt)
        {
            DataTableAdapter da = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    da = uow.TechnicalAssistanceRepository.TasParamTypeMaterial_P(dt);
                    return da;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public TasParamTypeMaterial TasParamTypeMaterial_S(TasParamTypeMaterial obj)
        {
            try
            {
                using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
                {
                    if (obj.PtmID != 0)
                    {
                        ouw.TechnicalAssistanceRepository.Attach<TasParamTypeMaterial>(obj);
                    }
                    else
                    {
                        ouw.TechnicalAssistanceRepository.Add<TasParamTypeMaterial>(obj);
                    }

                    ouw.SaveChangesTransaction();
                    return obj;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw new Exception(ex.Message);
            }
        }

        public List<TasParamTypeMaterialCE> TasParamTypeMaterial_L(TasParamTypeMaterialFilter fl)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    List<TasParamTypeMaterialCE> da = new List<TasParamTypeMaterialCE>();
                    da = uow.TechnicalAssistanceRepository.TasParamTypeMaterial_L(fl);
                    return da;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

    }
}
