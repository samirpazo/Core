using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    public partial interface ISaleRepository
    {
        DataTableAdapter SleCriteriaAdvance_P(DataTableRequest dtr);
        List<SUN_CRITERCOBRANZACE> SunCobranza_List();
    }

}

