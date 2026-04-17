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
        public DataTableAdapter TasConfigurationPriceTransport_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasConfigurationPriceTransport_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public TasConfigurationPriceTransport TasConfigurationPriceTransport_S(TasConfigurationPriceTransport obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //List<TasTransportPriceRate> pricesRate = obj.ConfigurationPriceRate;
                    //obj.ConfigurationPriceRate = null;

                    if (obj.TcpID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasConfigurationPriceTransport>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasConfigurationPriceTransport>(obj);
                    }

                    //if (pricesRate != null)
                    //{
                    //    foreach (var item in pricesRate)
                    //    {
                    //        item.TcpID = obj.TcpID;

                    //        if (item.TrrID != 0)
                    //        {
                    //            uow.TechnicalAssistanceRepository.Attach(item);
                    //        }
                    //        else
                    //        {
                    //            uow.TechnicalAssistanceRepository.Add(item);
                    //        }
                    //    }
                    //}

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw new Exception("Registro ya existe");
                }
            }
            return obj;
        }


        public TasTransportGetPriceCE TasTransportGetPrice(TasTransportGetPriceFilter flt)
        {
            TasTransportGetPriceCE obj = new TasTransportGetPriceCE();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.TechnicalAssistanceRepository.TasTransportGetPrice(flt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
    }
}
