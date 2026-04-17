using System;
using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfCoolingChamber PrfCoolingChamber_S(PrfCoolingChamber obj)
        {
            PrfCoolingChamber cha = new PrfCoolingChamber();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CocID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfCoolingChamber>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfCoolingChamber>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return cha;

        }

        #region Paginación
        public DataTableAdapter PrfCoolingChamber_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfCoolingChamber_P(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return list;

        }
        #endregion


        public List<PrfCoolingChamberCE> PrfCoolingChamber_L(PrfCoolingChamberFilter obj)
        {
            List<PrfCoolingChamberCE> list = new List<PrfCoolingChamberCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //if (ChaID != 0)
                    //{

                    if (obj.InCamera == 0)
                    {
                        obj.InCamera = 2;
                    }
                    list = uow.FreshProductionRepository.PrfCoolingChamber_L(obj);
                    //}
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return list;
        }


        #region Cooling Chamber - Cargar Informacion de Pallet en Camara
        public PrfCoolingChamberCE PrfCoolingChamberPalletInCamera_S(PrfCoolingChamberFilter obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfCoolingChamberPalletInCamera_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion



        #region reporte - distribución de pallets y medida de temperatura en tunel
        public DataTable PrfDistributionPalletTemperatureTunnelReport(int ChaID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfDistributionPalletTemperatureTunnelReport(ChaID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


        #region reporte - Control de temperatura en camara de producto terminado
        public DataTable PrfControlTemperatureChamberProductFinishReport(int ChaID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfControlTemperatureChamberProductFinishReport(ChaID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


        #region - Reporte de productividad de tunel
        public List<PrfCoolingChamberBatchExcelCE> PrfCoolingChamberBatch_Report(PrfCoolingChamberBatchFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfCoolingChamberBatch_Report(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


    }
}
