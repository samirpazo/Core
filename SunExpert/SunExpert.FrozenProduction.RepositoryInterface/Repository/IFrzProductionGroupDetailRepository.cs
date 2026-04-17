using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzProductionGroupDetailCE> FrzProductionGroupDetailByID_L(FrzProductionGroupDetailCE obj);

        int FrzCtnAssignTypeRoll_UPD(FrzProductionGroupDetailCE obj);
    }
}
