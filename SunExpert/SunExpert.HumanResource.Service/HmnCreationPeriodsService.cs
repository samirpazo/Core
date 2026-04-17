using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnCreationPeriods_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCreationPeriods_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public HmnCreationPeriods HmnCreationPeriods_Save(HmnCreationPeriods obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PdsID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnCreationPeriods>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnCreationPeriods>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }

        public List<HmnCreationPeriods> HmnCreationPeriods_L(byte type, int? year)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCreationPeriods_L(type, year);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
