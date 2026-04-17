using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzBoardingChamber_P(DataTableRequest dt);

        FrzBoardingChamber FrzBoardingChamber_Save(FrzBoardingChamber obj);

        List<FrzBoardingChamberCE> FrzBoardingChamber_ListPalletOutput();


        FrzBoardingChamberCE FrzBoardingChamber_Search(int ExpID);


        List<FrzBoardingChamberCE> FrzBoardingChamber_ListChamber();


        List<FrzBoardingChamberCE> FrzBoardingChamber_L(FrzBoardingChamberCE obj);

        List<FrzBoardingChamberCE> FrzBoardingChamber_PalletMovimientsList(FrzBoardingChamberCE obj);


    }
}
