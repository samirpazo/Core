using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityRepository
    {
        #region Paginación
        public DataTableAdapter TltTaskProyectPermit_P(DataTableRequest dt)
        {
            return _DbContext.TltTaskProyectPermit_P(dt);
        }
        #endregion

        public void SaveAllPermit(int TkpID, byte TypeNivelUsr, string usrs, int update)
        {
            _DbContext.SaveAllPermit(TkpID, TypeNivelUsr, usrs, update);
        }
    }
}
