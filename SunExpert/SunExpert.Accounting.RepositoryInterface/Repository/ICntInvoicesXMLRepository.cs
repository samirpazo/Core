using System.Collections.Generic;
using SunExpert.Accounting.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.Accounting.RepositoryInterface.Repository
{
    public partial interface IAccountingRepository
    {
        DataTableAdapter CntInvoicesXML_P(DataTableRequest dt);
        List<CntInvoicesXMLDetailCE> CntInvoicesXML_Detail(CntInvoicesXMLCE req);
    }
}
