using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;
using SunExpert.Sale.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        DataTableAdapter SleCriteriaCollection_P(DataTableRequest dt);
        SleCriteriaCollection SleCriteriaCollection_Save(SleCriteriaCollection obj);
        List<SleCriteriaAdvanceCE> SleCriteriaAdvance_List();
        List<PrfPackingCustomerCE> PrfPackingCustomer_List(string search);
    }
}