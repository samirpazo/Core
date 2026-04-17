using System.Collections.Generic;
using System.Threading.Tasks;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.Security.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnJournalEntryCEByPagination(DataTableRequest dt, HmnJournalEntryCE obj);
        void HmnJournalEntryLoadSAP(SecUserSAPCE obj);
        Task HmnJournalEntryLoadSAP_API(SecUserSAPCE obj);
        List<HmnJournalEntryCE> HmnJournalEntryCEListLoad();
        void HmnJournalEntryCEUpdate(HmnJournalEntryCE obj);
    }
}
