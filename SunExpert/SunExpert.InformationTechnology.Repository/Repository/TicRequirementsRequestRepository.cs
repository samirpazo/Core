using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        public DataTableAdapter TicRequirementsRequest_P(DataTableRequest dt)
        {
            return _DbContext.TicRequirementsRequest_P(dt);
        }

        public List<TicTaskProjectCE> TicTaskProjec(string search)
        {
            return _DbContext.TicTaskProjec(search);
        }

    }
}
