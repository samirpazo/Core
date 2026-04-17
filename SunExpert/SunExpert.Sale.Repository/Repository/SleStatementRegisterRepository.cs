using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter SleStatementRegister_P(DataTableRequest dtr)
        {
            return _DbContext.SleStatementRegister_P(dtr);
        }
        public SleStatementRegister SleStatementRegister_L(SleStatementRegisterFilter obj)
        {
            return _DbContext.SleStatementRegister_L(obj);
        }
    }
}
