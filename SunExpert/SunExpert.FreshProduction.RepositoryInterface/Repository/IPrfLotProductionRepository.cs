using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository : IRepositoryDev
    {
        DataTableAdapter PrLotProduction_P(DataTableRequest dr);
        List<PrfBoardingScheduleCE> BoardingSchedule_List();
        List<PrfMaterialReceptionCE> MaterialReceptionList_List(string MarNumberReferralGuide);
        List<PrfMaterialReceptionCE> LotDetailList_List(int lote);
        List<PrfLotProductionFilterCE> PrfLotProductionByFilter(DataTableRequest dt);

    }
}