using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        #region Save
        public PrfAssignCaliberPerson PrfAssignCaliberPerson_Save(PrfAssignCaliberPerson obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.AcpID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfAssignCaliberPerson>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfAssignCaliberPerson>(obj);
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

        #region Cargar Permisos por Usuario 
        public List<PrfAssignCaliberPersonPermissionsCE> PrfAssignCaliberPersontPermissions_S(int PrsID, int VrtID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfAssignCaliberPersontPermissions_S(PrsID, VrtID);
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
