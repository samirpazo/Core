using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Paginacion
        public DataTableAdapter HmnDistributionControlWorker_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnDistributionControlWorker_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Guardar
        public HmnDistributionControlWorker HmnDistributionControlWorker_S(HmnDistributionControlWorker obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DscID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnDistributionControlWorker>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnDistributionControlWorker>(obj);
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
        #endregion

        #region Guardar Masivo
        public HmnDistributionControlWorker HmnDistributionControlWorker_SM(List<HmnDistributionControlWorker> obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj != null)
                    {
                        uow.HumanResourceRepository.Add<HmnDistributionControlWorker>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj.First();
            }
        }
        #endregion
    }
}
