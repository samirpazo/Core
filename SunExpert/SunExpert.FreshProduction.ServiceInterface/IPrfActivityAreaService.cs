using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter ActivityArea_P(DataTableRequest dr);
        void ActivityArea_Save(PrfActivityArea obj);
        List<PrfActivityAreaCE> ActivityArea_List(byte TypeShip, int typearea);
    }
}
