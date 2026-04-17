using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfChamber_P(DataTableRequest dt)
        {
            return _DbContext.PrfChamber_P(dt);
        }


        public List<PrfChamberCE> PrfChamber_L(PrfChamberCE filter)
        {
            return _DbContext.PrfChamber_L(filter);
        }

        public DataTableAdapter PrfChamberPosition_P(DataTableRequest dt)
        {
            return _DbContext.PrfChamberPosition_P(dt);
        }

        public List<PrfChamberPositionCE> PrfChamberPosition_L(PrfChamberPositionCE obj)
        {
            return _DbContext.PrfChamberPosition_L(obj);
        }


    }
}
