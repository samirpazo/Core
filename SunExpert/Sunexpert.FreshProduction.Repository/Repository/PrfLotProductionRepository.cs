using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfLotProductionFilterCE> PrfLotProductionByFilter(DataTableRequest dt)
        {
            return _DbContext.PrfLotProductionByFilter(dt);
        }
        public DataTableAdapter PrLotProduction_P(DataTableRequest obj)
        {
            return _DbContext.PrfLotProductionByPagination(obj);
        }
        public List<PrfBoardingScheduleCE> BoardingSchedule_List()
        {
            return _DbContext.BoardingSchedule_List();
        }
        public List<PrfMaterialReceptionCE> MaterialReceptionList_List(string MarNumberReferralGuide)
        {
            return _DbContext.MaterialReceptionList_List(MarNumberReferralGuide);
        }

        // esta es pata 
        public List<PrfMaterialReceptionCE> LotDetailList_List(int lote)
        {
            return _DbContext.LotDetailList_List(lote);
        }
    }
}

