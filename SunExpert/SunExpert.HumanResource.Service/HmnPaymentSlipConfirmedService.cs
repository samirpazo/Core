using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public HmnPaymentSlipResultCE HmnPaymentSlipConfirmed_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnPaymentSlipConfirmed_P(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public List<HmnPaymentSlipListCE> HmnPaymentsConfirmed_L(HmnPaymentSlideConfirmedFilter flt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnPaymentsConfirmed_L(flt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<HmnTypeDocumentPaymentSlip> HmnTypeDocumentPaymentSlip_L()
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnTypeDocumentPaymentSlip_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
