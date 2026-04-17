using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    //internal interface IExtProvisionalNotesService
    public partial interface IExternalTradeService
    {
        bool ExtProvisionalNotes_save(List<ExtProvisionalNotes> obj);



    }
}
