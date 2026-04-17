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
        public DataTableAdapter TasTransportPaymentRecord_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportPaymentRecord_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public TasTransportPaymentRecord TasTransportPaymentRecord_S(TasTransportPaymentRecord obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PymID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasTransportPaymentRecord>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasTransportPaymentRecord>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }


        public List<TasTransportPaymentRecord> TasTransportPaymentRecord_Massive(List<TasTransportPaymentRecord> list)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in list)
                    {
                        if (item.PymID != 0)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasTransportPaymentRecord>(item);
                        }
                        else
                        {
                            uow.TechnicalAssistanceRepository.Add<TasTransportPaymentRecord>(item);
                        }
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return list;
            }
        }
    }
}
