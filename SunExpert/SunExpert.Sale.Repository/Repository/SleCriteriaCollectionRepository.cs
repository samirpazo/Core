using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter SleCriteriaCollection_P(DataTableRequest dtr)
        {
            return _DbContext.SleCriteriaCollection_P(dtr);
        }

        public List<SleCriteriaAdvanceCE> SleCriteriaAdvance_List()
        {
            return _DbContext.SleCriteriaAdvance_List();
        }

        public List<PrfPackingCustomerCE> PrfPackingCustomer_List(string search)
        {
            return _DbContext.PrfPackingCustomer_List(search);
        }
    }
}
