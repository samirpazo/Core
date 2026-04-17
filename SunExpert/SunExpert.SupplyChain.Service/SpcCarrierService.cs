using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using SunExpert.SupplyChain.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.Service
{
    public partial class SupplyChainService
    {
        public DataTableAdapter SpcCarrier_P(DataTableRequest dtr)
        {
            try
            {
                using (ISupplyChainUoW uow = GetUoWInstance())
                {
                    var answer = uow.SupplyChainRepository.SpcCarrier_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public List<SpcCarrierCE> SpcCarrier_L(SpcCarrierFilter obj)
        {
            try
            {
                List<SpcCarrierCE> list = new List<SpcCarrierCE>();
                using (ISupplyChainUoW uow = GetUoWInstance())
                {
                    list = uow.SupplyChainRepository.SpcCarrier_L(obj);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public SpcCarrier SpcCarrier_S(SpcCarrier obj)
        {
            using (ISupplyChainUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SpcID != 0)
                    {
                        uow.SupplyChainRepository.Attach<SpcCarrier>(obj);
                    }
                    else
                    {
                        uow.SupplyChainRepository.Add<SpcCarrier>(obj);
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
