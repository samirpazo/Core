using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region  Assign License Vehicle - Save
        TasAssignLicenseVehicle TasAssignLicenseVehicle_Save(TasAssignLicenseVehicle obj);
        #endregion

        #region  Assign License Vehicle - Paginated
        DataTableAdapter TasAssignLicenseVehicle_P(DataTableRequest dt);
        #endregion

    }
}
