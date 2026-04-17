using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        SleStatementRegister SleStatementRegister_S(SleStatementRegister obj);
        DataTableAdapter SleStatementRegister_P(DataTableRequest dtr);
        SleStatementRegister SleStatementRegister_L(SleStatementRegisterFilter obj);
    }
}
