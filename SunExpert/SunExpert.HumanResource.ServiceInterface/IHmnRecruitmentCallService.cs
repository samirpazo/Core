using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {

        List<HmnRecruitmentCall> HmnRecruitmentCall_L();

    }
}
