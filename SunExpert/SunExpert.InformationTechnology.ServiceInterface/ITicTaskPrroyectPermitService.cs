using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.Security.Domain;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {
        #region Paginacion
        DataTableAdapter TicTaskProyectPermit_P(DataTableRequest obj);
        #endregion

        #region Guardar
        TicTaskProyectPermit TicTaskProyectPermit_Save(TicTaskProyectPermit obj);
        #endregion
        void SaveAllPermit(int TkpID, byte TypeNivelUsr, List<SecUserCE> usrs, int requestID);

    }
}
