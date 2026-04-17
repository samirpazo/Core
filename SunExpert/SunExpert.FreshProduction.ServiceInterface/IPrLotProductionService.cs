using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        void PrfLotProduction_Save(PrfLotProduction obj);
        DataTableAdapter PrLotProduction_P(DataTableRequest dr);
        List<PrfBoardingScheduleCE> BoardingSchedule_List();
        List<PrfMaterialReceptionCE> MaterialReceptionList_List(string MarNumberReferralGuide);
        List<PrfLotProductionFilterCE> PrfLotProductionByFilter(DataTableRequest dt);

    }
}

