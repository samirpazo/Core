using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        DataTableAdapter FrzSelectionLot_P(DataTableRequest dt);

        void FrzSelectionLot_SAP(FrzSelectionLotCE obj, SecUserSAPCE userSAP);

    }
}
