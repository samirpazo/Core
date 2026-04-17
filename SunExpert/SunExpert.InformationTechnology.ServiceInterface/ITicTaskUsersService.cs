using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {
        DataTableAdapter TicTaskUsers_P(DataTableRequest obj);
        TicTaskUsers TicTaskUsers_S(TicTaskUsers obj);
    }
}
