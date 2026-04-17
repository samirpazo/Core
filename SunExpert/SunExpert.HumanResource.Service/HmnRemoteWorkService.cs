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
        #region Paginacion
        public DataTableAdapter HmnRemoteWork_P(DataTableRequest obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnRemoteWork_P(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Guardar
        public HmnRemoteWork HmnRemoteWork_S(HmnRemoteWork obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RtwID != 0)
                    {
                        uow.HumanResourceRepository.Attach(obj);

                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnRemoteWork>(obj);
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
        #endregion

        #region Listar
        public List<HmnRemoteWork> HmnRemoteWork_L()
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnRemoteWork_L();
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
