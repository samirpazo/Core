using System;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        #region Paginación
        public DataTableAdapter PrfTagBaler_P(DataTableRequest dtr)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfTagBaler_P(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion

        #region Guardar
        public PrfTagBaler PrfTagBaler_Save(PrfTagBaler obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TbrID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfTagBaler>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfTagBaler>(obj);
                    }
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


        #region Buscar por persona y presentación
        public PrfTagBalerCE PrfTagBaler_Search(PrfTagBalerCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfTagBaler_Search(obj);
                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion
    }
}
