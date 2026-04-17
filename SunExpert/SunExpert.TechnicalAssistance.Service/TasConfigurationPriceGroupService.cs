using System;
using System.Collections.Generic;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        #region Insertar - Configuración de precios por grupo de certificaciones
        public TasConfigurationPriceGroup TasConfigurationPriceGroup_Save(TasConfigurationPriceGroup obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CpgID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasConfigurationPriceGroup>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasConfigurationPriceGroup>(obj);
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


        #region Listar agrupaciones de configuraciones de precios por certificacion
        public List<TasConfigurationPriceGroupCE> TasConfigurationPriceGroup_L()
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasConfigurationPriceGroup_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Listar detalles de agrupaciones de configuraciones de precios por certificacion
        public List<TasConfigurationPriceGroupDetailCE> TasConfigurationPriceGroupDetail_L(int CpgID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasConfigurationPriceGroupDetail_L(CpgID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public List<TasConfigurationPrise> TasConfigurationPriceRange_Save(List<TasConfigurationPrise> obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.Count > 0)
                    {
                        uow.TechnicalAssistanceRepository.Add<TasConfigurationPrise>(obj);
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
    }
}
