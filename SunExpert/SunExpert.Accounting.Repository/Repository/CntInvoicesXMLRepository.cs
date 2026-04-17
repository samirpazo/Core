using SunExpert.Accounting.Domain.Customize;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.Accounting.Repository
{
    public partial class AccountingRepository
    {
        public DataTableAdapter CntInvoicesXML_P(DataTableRequest dt)
        {
            return _DbContext.CntInvoicesXML_P(dt);
        }

        public List<CntInvoicesXMLDetailCE> CntInvoicesXML_Detail(CntInvoicesXMLCE req)
        {
            return _DbContext.CntInvoicesXML_Detail(req);
        }
    }
}
