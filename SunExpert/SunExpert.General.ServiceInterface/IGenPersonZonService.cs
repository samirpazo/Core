using System.Collections.Generic;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        List<GenPersonZonCE> GenPersonZon_List(string Search);
        List<GenPersonSubZon> GenPersonSubZon_List(int PszZonID);
    }
}
