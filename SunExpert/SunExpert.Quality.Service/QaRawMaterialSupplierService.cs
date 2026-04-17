using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Quality.Domain.Entity;
using SunExpert.Quality.RepositoryInterface;
using System;

namespace SunExpert.Quality.Service
{
    public partial class QualityService
    {
        public DataTableAdapter QaRawMaterialSupplier_P(DataTableRequest dtr)
        {
            try
            {
                using (IQualityUoW uow = GetUoWInstance())
                {
                    var answer = uow.QualityRepository.QaRawMaterialSupplier_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public QaRawMaterialSupplier QaRawMaterialSupplier_S(QaRawMaterialSupplier obj)
        {
            using (IQualityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RmsID != 0)
                    {
                        uow.QualityRepository.Attach<QaRawMaterialSupplier>(obj);
                    }
                    else
                    {
                        uow.QualityRepository.Add<QaRawMaterialSupplier>(obj);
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

        //public List<SpcCarrierCE> SpcTrafficViolationCarrier_L()
        //{
        //    try
        //    {
        //        List<SpcCarrierCE> list = new List<SpcCarrierCE>();
        //        using (ISupplyChainUoW uow = GetUoWInstance())
        //        {
        //            list = uow.SupplyChainRepository.SpcTrafficViolationCarrier_L();
        //            return list;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LogHelper.Log(LogTarget.File, ex);
        //        throw ex;
        //    }
        //}

        //public List<MngDriverVehicleCarrierCE> SpcTrafficViolationVehicle_L(SpcTrafficViolationFilter filter)
        //        {
        //            try
        //            {
        //                List<MngDriverVehicleCarrierCE> list = new List<MngDriverVehicleCarrierCE>();
        //                using (ISupplyChainUoW uow = GetUoWInstance())
        //                {
        //                    list = uow.SupplyChainRepository.SpcTrafficViolationVehicle_L(filter);
        //                    return list;
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                LogHelper.Log(LogTarget.File, ex);
        //throw ex;
        //            }
        //        }
    }
}
