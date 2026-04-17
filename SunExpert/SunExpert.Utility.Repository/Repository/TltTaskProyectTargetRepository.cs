using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityRepository
    {
        public DataTableAdapter TltTaskProyectTarget_P(DataTableRequest dt)
        {
            return _DbContext.TltTaskProyectTarget_P(dt);
        }
    }
}
