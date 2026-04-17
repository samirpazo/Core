using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        DataTableAdapter TicRequirementsRequest_P(DataTableRequest obj);

        List<TicTaskProjectCE> TicTaskProjec(string search);

    }
}
