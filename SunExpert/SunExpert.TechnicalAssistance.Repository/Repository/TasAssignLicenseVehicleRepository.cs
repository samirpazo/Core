using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        #region Assign License Vehicle - Paginated

        public DataTableAdapter TasAssignLicenseVehicle_P(DataTableRequest dt)
        {
            return _DbContext.TasAssignLicenseVehicle_P(dt);
        }

        #endregion

    }
}
