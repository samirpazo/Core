using SunExpert.Helper.Plugin;

namespace SunExpert.Utility.RepositoryInterface.Repository
{
    public partial interface IUtilityRepository
    {
        #region Paginacion
        DataTableAdapter TltTaskProyect_P(DataTableRequest obj, int requestID);
        #endregion
    }
}
