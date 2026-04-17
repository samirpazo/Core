using SunExpert.InformationTechnology.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region Listar todos los proyectos
        List<TicProjectCE> TicProject_List();
        #endregion
    }
}
