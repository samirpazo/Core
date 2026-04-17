using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnScheduleWorkerDetail_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnScheduleWorkerDetail_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public HmnScheduleWorkerDetail HmnScheduleWorkerDetail_S(HmnScheduleWorkerDetail obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    //Console.WriteLine($"SwdID: {obj.SwdID}, SdwID: {obj.SdwID}");
                    uow.HumanResourceRepository.Attach<HmnScheduleWorkerDetail>(obj);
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

        public List<HmnScheduleWorkerDetailCE> HmnScheduleWorkerDetail_L(int SdwID)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnScheduleWorkerDetail_L(SdwID);
                    return answer;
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
