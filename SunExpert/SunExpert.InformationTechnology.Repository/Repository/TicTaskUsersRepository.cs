using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        public DataTableAdapter TicTaskUsers_P(DataTableRequest dt)
        {
            return _DbContext.TicTaskUsers_P(dt);
        }
    }
}
