using System;
using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Save HmnWeeklyProjection
        public HmnWeeklyProjection HmnWeeklyProjection_Save(HmnWeeklyProjection obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WprID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnWeeklyProjection>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnWeeklyProjection>(obj);
                    }
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Pagination HmnWeeklyProjection
        public DataTableAdapter HmnWeeklyProjection_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnWeeklyProjection_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        
        #region List HmnWeeklyProjection
        public List<HmnWeeklyProjectionCE> HmnWeeklyProjection_L()
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnWeeklyProjection_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}