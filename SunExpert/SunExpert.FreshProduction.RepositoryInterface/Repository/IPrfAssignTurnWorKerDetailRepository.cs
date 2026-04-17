using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository : IRepositoryDev
    {
        DataTableAdapter PrfTurnDetail_P(DataTableRequest dr);
        DataTableAdapter PrfTurnDetail_P2(DataTableRequest dr);
        List<GenParameterQRCE> qr_List();
    }
}
