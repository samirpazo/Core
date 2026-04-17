using SunExpert.Helper.Plugin;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        #region Paginación
        public DataTableAdapter TicTaskProyectPermit_P(DataTableRequest dt)
        {
            return _DbContext.TicTaskProyectPermit_P(dt);
        }
        #endregion

        public void SaveAllPermit(int TkpID, byte TypeNivelUsr, string usrs, int update)
        {
            _DbContext.SaveAllPermit(TkpID, TypeNivelUsr, usrs, update);
        }

    }
}
