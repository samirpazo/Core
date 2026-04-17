using System;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        #region Actualizar los parametros de especificaciones tecnicas
        public FrzTechnicalSpecificationCE FrzTechnicalSpecification_save(FrzTechnicalSpecificationCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzTechnicalSpecification_save(obj);
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Traer los parametros de acuerdo al cultivo
        public FrzTechnicalSpecificationCE FrzTechnicalSpecification_GetParams(FrzTechnicalSpecificationCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    FrzTechnicalSpecificationCE dta = (uow.FrozenProductionRepository.FrzTechnicalSpecification_GetParams(obj));

                    return dta;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}
