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
        public DataTableAdapter TltTaskProyect_P(DataTableRequest dt, int requestID)
        {
            return _DbContext.TltTaskProyect_P(dt, requestID);
        }
    }
}
