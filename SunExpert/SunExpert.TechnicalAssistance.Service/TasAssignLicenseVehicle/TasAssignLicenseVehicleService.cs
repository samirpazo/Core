using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        #region Assign License Vehicle - Paginated

        public DataTableAdapter TasAssignLicenseVehicle_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAssignLicenseVehicle_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Assign License Vehicle  - Grabar
        public TasAssignLicenseVehicle TasAssignLicenseVehicle_Save(TasAssignLicenseVehicle obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.cAssignLicenseID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasAssignLicenseVehicle>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasAssignLicenseVehicle>(obj);

                    }

                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    throw new Exception("Vehiculo con Catergoria ya fue registrado");
                }
            }
            return obj;
        }
        #endregion
    }
}
