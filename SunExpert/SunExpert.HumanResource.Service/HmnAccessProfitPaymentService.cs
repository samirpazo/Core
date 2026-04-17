using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnAccessProfitPayment_P(DataTableRequest dtr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnAccessProfitPayment_P(dtr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }

        public void HmnAccessProfitPaymentSave(HmnAccessProfitPayment list)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<HmnAccessProfitPayment>(list);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void HmnAccessProfitPaymentSaveMassive(List<HmnAccessProfitPayment> list)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnAccessProfitPayment>(list);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

    }
}
