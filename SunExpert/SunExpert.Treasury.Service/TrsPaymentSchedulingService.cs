using Sunexpert.Treasury.Domain.Entity;
using Sunexpert.Treasury.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.Treasury.Service
{
    public partial class TreasuryService
    {
        public List<TrsPaymentScheduling> TrsPaymentScheduling_L()
        {
            try
            {
                List<TrsPaymentScheduling> list = new List<TrsPaymentScheduling>();
                using (ITreasuryUoW uow = GetUoWInstance())
                {
                    list = uow.TreasuryRepository.TrsPaymentScheduling_L();
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public List<TrsPaymentSchedulingDetail> TrsPaymentSchedulingPays_List(int PsgId)
        {
            List<TrsPaymentSchedulingDetail> dta = new List<TrsPaymentSchedulingDetail>();

            using (ITreasuryUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.TreasuryRepository.TrsPaymentSchedulingPays_List(PsgId);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }

        public List<TrsScheduledPayments> TrsPaymentScheduling_LP()
        {
            try
            {
                List<TrsScheduledPayments> list = new List<TrsScheduledPayments>();
                using (ITreasuryUoW uow = GetUoWInstance())
                {
                    list = uow.TreasuryRepository.TrsPaymentScheduling_LP();
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public DataTableAdapter TrsPaymentScheduling_P(DataTableRequest dtr)
        {
            try
            {
                using (ITreasuryUoW uow = GetUoWInstance())
                {
                    var answer = uow.TreasuryRepository.TrsPaymentScheduling_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public TrsPaymentScheduling TrsPaymentScheduling_S(TrsPaymentScheduling obj)
        {

            using (ITreasuryUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PsgId != 0)
                    {
                        List<TrsPaymentSchedulingDetail> details = obj.itemsDetail;
                        obj.itemsDetail = null;
                        uow.TreasuryRepository.Attach(obj);

                        if (details != null)
                        {

                            for (int i = 0; i < details.Count; i++)
                            {

                                if (details[i].PsgDId != 0)
                                {
                                    uow.TreasuryRepository.Attach(details[i]);
                                }
                                else
                                {
                                    details[i].PsgId = obj.PsgId;
                                    uow.TreasuryRepository.Add(details[i]);
                                }
                            }
                        }
                    }
                    else
                    {
                        uow.TreasuryRepository.Add<TrsPaymentScheduling>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
    }
}