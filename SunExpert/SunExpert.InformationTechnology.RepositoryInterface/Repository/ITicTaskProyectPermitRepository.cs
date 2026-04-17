using SunExpert.Helper.Plugin;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region Paginacion
        DataTableAdapter TicTaskProyectPermit_P(DataTableRequest obj);
        #endregion
        void SaveAllPermit(int TkpID, byte TypeNivelUsr, string usrs, int update);
    }
}
