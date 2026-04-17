using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.Accounting.ServiceInterface
{
    public partial interface IAccountingService
    {
        DataTableAdapter CntBudget_P(DataTableRequest dtr);
        //List<CntBudget> CntBudget_Save(ref CntBudget obj);
        int CreateBudget(CntBudget ntp, int usrCreate);
        int CntBudget_SaveDetail(CntbudgetDetail wkr, int usrCreate);
        int CntBudget_S(CntBudget wkr, int usrCreate);
        List<CntBudgetDetailCE> CntBudgetDetail_L(CntBudgetDetailCE dr);
    }
}
