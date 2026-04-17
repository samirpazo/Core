using System.Collections.Generic;
using SunExpert.InformationTechnology.Domain.Customize;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {
        #region Listar todos los proyectos
        List<TicProjectCE> TicProject_List();
        #endregion
    }
}
