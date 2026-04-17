using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {



        #region Assignement Vehicle - Driver - Listar vehiculos segun configuracion
        public List<TasAssignementVehicleCE> TasAssignementDriverVehicle_L()
        {


            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    List<TasAssignementVehicleCE> list = new List<TasAssignementVehicleCE>();
                    list = uow.TechnicalAssistanceRepository.TasAssignementDriverVehicle_L();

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



        public DataTableAdapter TasAssistementDriverVehicle_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAssistementDriverVehicle_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }
        public TasAssistementDriverVehicleCE TasAssistementDriverVehicleByCarrier_S(string dni)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasAssistementDriverVehicleByCarrier_S(dni);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }
        public List<TasAssistementDriverVehicleCE> listVehicle(TasVehicleFilter obj)
        {
            try
            {
                using (ITechnicalAssistanceUoW uow = GetUoWInstance())
                {
                    return uow.TechnicalAssistanceRepository.listVehicle(obj);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
