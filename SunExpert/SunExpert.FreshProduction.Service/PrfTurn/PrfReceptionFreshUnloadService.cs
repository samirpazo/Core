using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public void PrfReceptionFreshUnload_Save(PrfReceptionFreshUnload obj)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RftID == 0)
                        uow.FreshProductionRepository.Add<PrfReceptionFreshUnload>(obj);
                    else uow.FreshProductionRepository.Attach<PrfReceptionFreshUnload>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public DataTableAdapter PrfReceptionFreshUnload_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfReceptionFreshUnload_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public DataTable PrfReceptionFreshUnload_R(PrfReceptionFreshUnloadCE obj)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFreshUnload_R(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #region - verificar si la reception ya tiene un inicio de descarga
        public PrfReceptionFreshUnloadCE PrfReceptionFreshUnload_SearchByRcfID(int RcfID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFreshUnload_SearchByRcfID(RcfID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion

        #region - obtener flujo de un camion por numero de guia
        public List<PrfReceptionFreshUnloadExcelCE> PrfReceptionFreshUnload_L(PrfReceptionFreshUnloadFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFreshUnload_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion



        #region Reception Unload - Cargar Guia de Remision + Placa
        public List<PrfReceptionUnloadGuideCE> PrfReceptionUnloadGuide_L(PrfReceptionUnloadGuideCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionUnloadGuide_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion


        #region Reception Unload - Parada de cuadrillas
        public PrfReceptionFreshUnloadStop PrfReceptionFreshStopUnload_S(PrfReceptionFreshUnloadStop obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RfsID == 0)
                    {
                        uow.FreshProductionRepository.Add<PrfReceptionFreshUnloadStop>(obj);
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


        public int PrfReceptionUnloadGuide_GetNumberPersonByGang(int AtaID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionUnloadGuide_GetNumberPersonByGang(AtaID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
    }
}
