using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Paginacion
        public DataTableAdapter HmnDistributionControl_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnDistributionControl_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Listado de Trabajadores Activos
        public List<HmnWorketActiveCE> HmnDistributionControl_L(HmnDistributionControlFilter dt)
        {
            List<HmnWorketActiveCE> list = new List<HmnWorketActiveCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnDistributionControl_L(dt);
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
        public HmnDistributionControl HmnDistributionControl_S(HmnDistributionControl obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DscID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnDistributionControl>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnDistributionControl>(obj);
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
    }
}
