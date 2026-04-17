using SunExpert.Helper.Plugin;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {

        #region Paginacion
        DataTableAdapter TicLicense_P(DataTableRequest dt);
        #endregion

    }
}
