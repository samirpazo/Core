using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public List<HmnVacationsControlCE> HmnVacationsControl_P(HmnVacationsControlFilter dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnVacationsControl_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public HmnVacationsControl HmnVacationsControl_S(HmnVacationsControl obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.VccID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnVacationsControl>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnVacationsControl>(obj);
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
