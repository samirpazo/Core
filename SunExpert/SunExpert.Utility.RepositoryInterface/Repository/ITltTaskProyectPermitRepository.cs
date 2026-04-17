using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.RepositoryInterface.Repository
{
    public partial interface IUtilityRepository
    {
        DataTableAdapter TltTaskProyectPermit_P(DataTableRequest obj);
        void SaveAllPermit(int TkpID, byte TypeNivelUsr, string usrs, int update);
    }
}
