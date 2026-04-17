using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository : IRepositoryDev
    {
        DataTableAdapter ActivityArea_P(DataTableRequest dr);
        List<PrfActivityAreaCE> ActivityArea_List(byte TypeShip, int typearea);
    }
}