using System.Collections.Generic;
using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.Accounting.ServiceInterface
{
    public partial interface IAccountingService
    {
        DataTableAdapter CntInvoicesXML_P(DataTableRequest dtr);
        List<CntInvoicesXMLDetailCE> CntInvoicesXML_Detail(CntInvoicesXMLCE req);
        List<CntInvoicesXMLCE> CntInvoicesXML_Save(ref CntInvoicesXML obj);
    }
}
