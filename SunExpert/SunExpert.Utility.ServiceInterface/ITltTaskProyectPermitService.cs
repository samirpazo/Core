using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Utility.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.Utility.ServiceInterface
{
    public partial interface IUtilityService
    {
        DataTableAdapter TltTaskProyectPermit_P(DataTableRequest obj);
        TltTaskProyectPermit TltTaskProyectPermit_Save(TltTaskProyectPermit obj);
        void SaveAllPermit(int TkpID, byte TypeNivelUsr, List<SecUserCE> usrs, int requestID);
    }
}
