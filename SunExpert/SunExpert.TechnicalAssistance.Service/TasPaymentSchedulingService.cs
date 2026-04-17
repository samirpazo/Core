using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasPaymentScheduling_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasPaymentScheduling_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<TasPaymentScheduling> TasPaymentScheduling_L()
        {
            List<TasPaymentScheduling> list = new List<TasPaymentScheduling>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                list = uow.TechnicalAssistanceRepository.TasPaymentScheduling_L();
            }

            return list;
        }

        public List<TasScheduledPayments> TasPaymentScheduling_LR(int RcfID)
        {
            List<TasScheduledPayments> list = new List<TasScheduledPayments>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                list = uow.TechnicalAssistanceRepository.TasPaymentScheduling_LR(RcfID);
            }

            return list;
        }

        public TasScheduledPayments TasScheduledPayments_S(TasScheduledPayments data)
        {
            TasScheduledPayments tcs = new TasScheduledPayments();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (data.SpsId != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasScheduledPayments>(data);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasScheduledPayments>(data);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return tcs;
            }
        }

        public TasScheduledPaymentsData TasScheduledPayments_SD(TasScheduledPaymentsData data)
        {
            TasScheduledPaymentsData tcs = new TasScheduledPaymentsData();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (data.SpdId != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasScheduledPaymentsData>(data);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasScheduledPaymentsData>(data);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return tcs;
            }
        }
    }
}
