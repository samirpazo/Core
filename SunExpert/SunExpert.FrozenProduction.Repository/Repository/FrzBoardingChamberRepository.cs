using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzBoardingChamber_P(DataTableRequest obj)
        {
            return _DbContext.FrzBoardingChamber_P(obj);
        }

        public FrzBoardingChamberCE FrzBoardingChamber_Search(int ExpID)
        {
            return _DbContext.FrzBoardingChamber_Search(ExpID);
        }


        public List<FrzBoardingChamberCE> FrzBoardingChamber_ListChamber()
        {
            return _DbContext.FrzBoardingChamber_ListChamber();
        }


        public List<FrzBoardingChamberCE> FrzBoardingChamber_L(FrzBoardingChamberCE obj)
        {
            return _DbContext.FrzBoardingChamber_L(obj);
        }


        public List<FrzBoardingChamberCE> FrzBoardingChamber_PalletMovimientsList(FrzBoardingChamberCE obj)
        {
            return _DbContext.FrzBoardingChamber_PalletMovimientsList(obj);
        }


    }
}
