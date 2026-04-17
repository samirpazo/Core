using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    public partial interface ISaleRepository
    {
        DataTableAdapter SleCriteriaCollection_P(DataTableRequest dtr);
        List<SleCriteriaAdvanceCE> SleCriteriaAdvance_List();
        List<PrfPackingCustomerCE> PrfPackingCustomer_List(string search);
    }

}
