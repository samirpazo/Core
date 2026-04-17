using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        #region Paginacion
        public DataTableAdapter PrfPresentationConfig_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfPresentationConfig_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Guardar
        public PrfPresentationConfig PrfPresentationConfig_Save(PrfPresentationConfig obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.PrcID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfPresentationConfig>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfPresentationConfig>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Listado de Presentaciones Config
        public List<PrfPresentationConfigCE> PrfPresentationConfig_List(string search)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPresentationConfig_List(search);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion
    }
}
