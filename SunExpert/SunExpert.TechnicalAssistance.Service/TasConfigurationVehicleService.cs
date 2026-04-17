using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {


        #region Config Vehicle - Listar todos los vehiculos tipo camion
        public List<TasVehicleCE> TasConfigurationVehicle_L()
        {


            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    List<TasVehicleCE> list = new List<TasVehicleCE>();
                    list = uow.TechnicalAssistanceRepository.TasConfigurationVehicle_L();

                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

        }
        #endregion

        #region Config Vehicle - Save

        public TasConfigurationVehicle ConfigurationVehicle_Save(TasConfigurationVehicle obj)
        {
            try
            {
                using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
                {
                    if (obj.CfvID != 0)
                    {
                        ouw.TechnicalAssistanceRepository.Attach<TasConfigurationVehicle>(obj);
                    }
                    else
                    {
                        ouw.TechnicalAssistanceRepository.Add<TasConfigurationVehicle>(obj);
                    }

                    ouw.SaveChangesTransaction();

                    return obj;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region Config Vehicle - Paginado
        public DataTableAdapter ConfigurationVehicle_P(DataTableRequest dr)
        {
            DataTableAdapter da = new DataTableAdapter();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                da = ouw.TechnicalAssistanceRepository.ConfigurationVehicle_P(dr);
            }
            return da;
        }

        #endregion
    }
}
