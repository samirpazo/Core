using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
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
        TicRequirementsRequest TicRequirementsRequest_Save(TicRequirementsRequest obj);
        DataTableAdapter TicRequirementsRequest_P(DataTableRequest obj);
        List<TicTaskProjectCE> TicTaskProjec(string search);

    }
}
