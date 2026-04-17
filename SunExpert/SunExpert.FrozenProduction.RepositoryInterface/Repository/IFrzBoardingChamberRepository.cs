using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzBoardingChamber_P(DataTableRequest dt);

        List<FrzBoardingChamberCE> FrzBoardingChamber_ListPalletOutput();

        FrzBoardingChamberCE FrzBoardingChamber_Search(int ExpID);


        List<FrzBoardingChamberCE> FrzBoardingChamber_ListChamber();


        List<FrzBoardingChamberCE> FrzBoardingChamber_L(FrzBoardingChamberCE obj);


        List<FrzBoardingChamberCE> FrzBoardingChamber_PalletMovimientsList(FrzBoardingChamberCE obj);


    }
}
