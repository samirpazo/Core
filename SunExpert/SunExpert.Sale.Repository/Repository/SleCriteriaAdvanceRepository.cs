using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter SleCriteriaAdvance_P(DataTableRequest dtr)
        {
            return _DbContext.SleCriteriaAdvance_P(dtr);
        }
        public List<SUN_CRITERCOBRANZACE> SunCobranza_List()
        {
            return _DbContext.SunCobranza_List();
        }
    }
}

