using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public DataTableAdapter ExtSeal_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (IExternalTradeUoW uow = GetUoWInstance())
                {
                    da = uow.ExternalTradeRepository.ExtSeal_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }
        public ExtSeal ExtSeal_S(ExtSeal obj)
        {
            ExtSeal seal = new ExtSeal();
            try
            {

                using (IExternalTradeUoW uow = GetUoWInstance())
                {
                    if (obj.SalID != 0)
                    {
                        uow.ExternalTradeRepository.Attach<ExtSeal>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtSeal>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
            return seal;
        }

        public List<ExtSealCE> ExtSeal_search(string SalNumber)
        {
            List<ExtSealCE> list = new List<ExtSealCE>();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtSeal_search(SalNumber);
                    return list;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}