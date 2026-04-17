using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.RepositoryInterface.Repository
{
    public partial interface IHumanResourceRepository
    {
        void HmnEntryPersonBus_Log(HmnEntryPersonBus obj);
    }
}
