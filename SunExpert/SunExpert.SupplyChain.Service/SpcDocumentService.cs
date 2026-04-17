using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.Service
{
    public partial class SupplyChainService
    {
        public DataTableAdapter SpcDocument_P(DataTableRequest dtr)
        {
            try
            {
                using (ISupplyChainUoW uow = GetUoWInstance())
                {
                    var answer = uow.SupplyChainRepository.SpcDocument_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public SpcDocument SpcDocument_S(SpcDocument obj)
        {
            using (ISupplyChainUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SpcdID != 0)
                    {
                        uow.SupplyChainRepository.Attach<SpcDocument>(obj);
                    }
                    else
                    {
                        uow.SupplyChainRepository.Add<SpcDocument>(obj);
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

        public List<SpcDocument> SpcDocument_L(int SpcID)
        {
            try
            {
                List<SpcDocument> list = new List<SpcDocument>();
                using (ISupplyChainUoW uow = GetUoWInstance())
                {
                    list = uow.SupplyChainRepository.SpcDocument_L(SpcID);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
    }
}
