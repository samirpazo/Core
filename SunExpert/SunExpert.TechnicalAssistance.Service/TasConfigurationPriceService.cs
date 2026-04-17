using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public void ConfigurationPrice_Save(TasConfigurationPrise obj)
        {
            try
            {
                using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
                {
                    if (obj.CfpID != 0)
                    {
                        ouw.TechnicalAssistanceRepository.Attach<TasConfigurationPrise>(obj);
                        ouw.SaveChangesTransaction();
                    }
                    else
                        ouw.TechnicalAssistanceRepository.Add<TasConfigurationPrise>(obj);
                    ouw.SaveChangesTransaction();

                }
            }
            catch (Exception e)
            {

                throw e;
            }

        }
        public DataTableAdapter ConfigurationPrice_P(DataTableRequest dtr)
        {
            DataTableAdapter da = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                da = uow.TechnicalAssistanceRepository.ConfigurationPrice_P(dtr);
            }
            return da;
        }
        public List<TasPaymentCategoryCE> Payment_list(string search, int typeCultive, int TypeDestiny)
        {
            List<TasPaymentCategoryCE> list = new List<TasPaymentCategoryCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                list = uow.TechnicalAssistanceRepository.Payment_list(search, typeCultive, TypeDestiny);
            }
            return list;
        }


        #region Configuration Price -  Verificar si existen precios espciales
        public TasConfigurationPriceExistsCE TasConfigurationPrice_Exsists()
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasConfigurationPrice_Exsists();
            }
        }
        #endregion

        #region Configuration Price -  Grabar Alerta de precio no existe
        public void TasConfigurationPriceAlert_Save(int UsrCreateID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                uow.TechnicalAssistanceRepository.TasConfigurationPriceAlert_Save(UsrCreateID);
            }
        }
        #endregion


        #region Leyner Save Masive Precios
        public void ConfigurationPrice_SaveMasive(List<TasConfigurationPrise> preciosObj)
        {
            try
            {
                using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
                {
                    foreach (var obj in preciosObj)
                    {
                        if (obj.CfpID != 0)
                        {
                            ouw.TechnicalAssistanceRepository.Attach<TasConfigurationPrise>(obj);
                            ouw.SaveChangesTransaction();
                        }
                        else
                            ouw.TechnicalAssistanceRepository.Add<TasConfigurationPrise>(obj);
                    }
                    
                    ouw.SaveChangesTransaction();
                }
            }
            catch (Exception e)
            {

                throw e;
            }

        }
        #endregion
    }
}
