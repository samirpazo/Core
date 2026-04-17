using System;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        #region Insertar - Configuración de precios por grupo de certificaciones detalles
        public TasConfigurationPriceGroupDetail TasConfigurationPriceGroupDetail_Save(TasConfigurationPriceGroupDetail obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CpgID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasConfigurationPriceGroupDetail>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasConfigurationPriceGroupDetail>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return obj;
            }
        }
        #endregion
    }
}
