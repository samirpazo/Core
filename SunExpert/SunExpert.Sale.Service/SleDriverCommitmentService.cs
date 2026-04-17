using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        public DataTableAdapter SleDriverCommitment_P(DataTableRequest dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SaleRepository.SleDriverCommitment_P(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return dta;
        }


        public SleDriverCommitment SleDriverCommitment_S(SleDriverCommitment obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DcmID != 0)
                    {
                        uow.SaleRepository.Attach<SleDriverCommitment>(obj);
                    }
                    else
                    {
                        uow.SaleRepository.Add<SleDriverCommitment>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return obj;
        }
    }
}
