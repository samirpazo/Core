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
        public DataTableAdapter HmnVacationsDetail_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnVacationsDetail_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public HmnVacationsDetail HmnVacationsDetail_S(HmnVacationsDetail obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.VcdID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnVacationsDetail>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnVacationsDetail>(obj);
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
