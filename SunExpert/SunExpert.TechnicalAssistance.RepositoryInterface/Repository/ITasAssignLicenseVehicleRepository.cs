using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {

        #region  Assign License Vehicle - Paginated
        DataTableAdapter TasAssignLicenseVehicle_P(DataTableRequest dt);
        #endregion

    }
}
