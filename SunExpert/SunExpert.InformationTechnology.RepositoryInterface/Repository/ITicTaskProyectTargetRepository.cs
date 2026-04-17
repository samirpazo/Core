using SunExpert.Helper.Plugin;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region Paginacion
        DataTableAdapter TaskProyectTarget_P(DataTableRequest obj);
        #endregion
    }
}
