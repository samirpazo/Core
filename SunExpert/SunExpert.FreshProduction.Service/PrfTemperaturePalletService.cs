using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        #region Temperature Pallet - Paginated 

        public DataTableAdapter PrfTemperaturePallet_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTemperaturePallet_P(dr);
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

        #region Temperature Pallet - Save
        public PrfTemperaturePalletPulpe PrfTemperaturePallet_I(PrfTemperaturePalletPulpe obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.CodID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfTemperaturePalletPulpe>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfTemperaturePalletPulpe>(obj);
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

        #region Temperature Pallet Environment - Save
        public PrfTemperaturePalletEnvironment PrfTemperaturePalletEnvironment_I(PrfTemperaturePalletEnvironment obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.CoeID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfTemperaturePalletEnvironment>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfTemperaturePalletEnvironment>(obj);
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


        #region Listar temperaturas por camara
        public List<PrfTemperaturePalletEnvironmentCE> PrfCoolingChamberTempEnvironment_L(PrfTemperaturePalletEnvironmentCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    return uow.FreshProductionRepository.PrfCoolingChamberTempEnvironment_L(obj);

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


        #region Listar temperaturas de pulpa por camara
        public List<PrfTemperaturePalletPulpeCE> PrfCoolingChamberTempPulpe_L(PrfTemperaturePalletPulpeCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    return uow.FreshProductionRepository.PrfCoolingChamberTempPulpe_L(obj);

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

    }
}
