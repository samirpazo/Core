using System.Collections.Generic;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.RepositoryInterface.Repository
{
    public partial interface IGeneralRepository
    {
        DataTableAdapter GenPosition_P(DataTableRequest dt);
        List<GenPositionCE> GenPosition_L();
    }
}