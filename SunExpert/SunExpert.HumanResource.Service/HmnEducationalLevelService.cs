using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public List<HmnEducationalLevel> HmnEducationalLevel_L()
        {
            try
            {
                List<HmnEducationalLevel> list = new List<HmnEducationalLevel>();
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    list = uow.HumanResourceRepository.HmnEducationalLevel_L();
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public DataTableAdapter HmnEducationalLevel_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnEducationalLevel_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public HmnEducationalLevel HmnEducationalLevel_S(HmnEducationalLevel obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LveID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnEducationalLevel>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnEducationalLevel>(obj);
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
