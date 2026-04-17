using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        List<PrfTurnPresentationCE> PrfTurnPresentation_L(int TrnID);


        DataTableAdapter PrfTurnPresentation_P(DataTableRequest dt);

    }
}
