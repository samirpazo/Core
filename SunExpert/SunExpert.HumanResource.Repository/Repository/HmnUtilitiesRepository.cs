using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        public DataTableAdapter HmnUtilities_P(DataTableRequest dtr)
        {
            return _DbContext.HmnUtilities_P(dtr);
        }

        public bool HmnUtilities_ChangeState(SecUtilitiesRegistrationCE entity)
        {
            return _DbContext.HmnUtilities_ChangeState(entity);
        }
    }
}
