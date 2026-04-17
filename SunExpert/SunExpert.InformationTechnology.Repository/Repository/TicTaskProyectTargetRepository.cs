using SunExpert.Helper.Plugin;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        #region Paginación
        public DataTableAdapter TaskProyectTarget_P(DataTableRequest dt)
        {
            return _DbContext.TaskProyectTarget_P(dt);
        }
        #endregion
    }
}
