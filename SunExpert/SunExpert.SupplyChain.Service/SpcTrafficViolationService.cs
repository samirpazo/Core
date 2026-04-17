using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Management.Domain.Customize;
using SunExpert.SupplyChain.Domain;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using SunExpert.SupplyChain.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.Service
{
    public partial class SupplyChainService
    {
        public DataTableAdapter SpcTrafficViolation_P(DataTableRequest dtr)
        {
            try
            {
                using (ISupplyChainUoW uow = GetUoWInstance())
                {
                    var answer = uow.SupplyChainRepository.SpcTrafficViolation_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public SpcTrafficViolation SpcTrafficViolation_S(SpcTrafficViolation obj)
        {
            using (ISupplyChainUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TrvID != 0)
                    {
                        uow.SupplyChainRepository.Attach<SpcTrafficViolation>(obj);
                    }
                    else
                    {
                        uow.SupplyChainRepository.Add<SpcTrafficViolation>(obj);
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

        public List<SpcCarrierCE> SpcTrafficViolationCarrier_L()
        {
            try
            {
                List<SpcCarrierCE> list = new List<SpcCarrierCE>();
                using (ISupplyChainUoW uow = GetUoWInstance())
                {
                    list = uow.SupplyChainRepository.SpcTrafficViolationCarrier_L();
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public List<MngDriverVehicleCarrierCE> SpcTrafficViolationVehicle_L(SpcTrafficViolationFilter filter)
        {
            try
            {
                List<MngDriverVehicleCarrierCE> list = new List<MngDriverVehicleCarrierCE>();
                using (ISupplyChainUoW uow = GetUoWInstance())
                {
                    list = uow.SupplyChainRepository.SpcTrafficViolationVehicle_L(filter);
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
