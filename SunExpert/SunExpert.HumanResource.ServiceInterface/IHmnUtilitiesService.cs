using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnUtilities_P(DataTableRequest dtr);
        bool HmnUtilities_ChangeState(SecUtilitiesRegistrationCE entity);
    }
}
