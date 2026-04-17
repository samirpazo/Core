using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public List<PrfTurnPresentationCE> PrfTurnPresentation_L(int TrnID)
        {
            return _DbContext.PrfTurnPresentation_L(TrnID);
        }

        public DataTableAdapter PrfTurnPresentation_P(DataTableRequest dt)
        {
            return _DbContext.PrfTurnPresentation_P(dt);
        }

    }
}
