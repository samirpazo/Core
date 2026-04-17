using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfTurnDetail_P(DataTableRequest dr);
        DataTableAdapter PrfTurnDetail_P2(DataTableRequest dr);
        void PrfTurndetail_Save(PrfAssignTurnWorKerDetail obj);
        List<GenParameterQRCE> qr_List();

        void PrfAssignTurnWorKerLabe_Save(PrfAssignTurnWorKerLabel obj);

    }
}
