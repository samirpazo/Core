using System.Collections.Generic;
using SunExpert.InformationTechnology.Domain.Customize;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        #region Listar todos los proyectos
        public List<TicProjectCE> TicProject_List()
        {
            return _DbContext.TicProject_List();
        }
        #endregion
    }
}
