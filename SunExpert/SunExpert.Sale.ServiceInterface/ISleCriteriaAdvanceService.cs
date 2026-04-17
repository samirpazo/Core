using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        DataTableAdapter SleCriteriaAdvance_P(DataTableRequest dt);
        SleCriteriaAdvance SleCriteriaAdvance_Save(SleCriteriaAdvance obj);
        List<SUN_CRITERCOBRANZACE> SunCobranza_List();

    }
}
