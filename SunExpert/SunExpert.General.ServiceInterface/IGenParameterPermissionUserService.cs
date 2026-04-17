using SunExpert.General.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        GenParameterPermissionUser ParameterPermissionUser_Save(GenParameterPermissionUser obj);
        List<GenParameterPermissionUser> ParameterPermissionUser_L(GenParameterPermissionUser obj);
    }
}
