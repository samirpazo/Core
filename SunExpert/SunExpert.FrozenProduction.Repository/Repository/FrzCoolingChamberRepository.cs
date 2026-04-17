using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCoolingChamber_P(DataTableRequest obj)
        {
            return _DbContext.FrzCoolingChamber_P(obj);
        }


        public List<FrzCoolingChamberCE> FrzCoolingChamber_L(FrzCoolingChamberFilter obj)
        {
            return _DbContext.FrzCoolingChamber_L(obj);
        }

        public List<FrzBoardingChamberCE> FrzBoardingChamber_ListPalletOutput()
        {
            return _DbContext.FrzBoardingChamber_ListPalletOutput();
        }


    }
}
