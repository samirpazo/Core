using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzProductionGroupDetailCE> FrzProductionGroupDetailByID_L(FrzProductionGroupDetailCE obj)
        {
            return _DbContext.FrzProductionGroupDetailByID_L(obj);
        }


        public int FrzCtnAssignTypeRoll_UPD(FrzProductionGroupDetailCE obj)
        {
            return _DbContext.FrzCtnAssignTypeRoll_UPD(obj);
        }
    }
}
