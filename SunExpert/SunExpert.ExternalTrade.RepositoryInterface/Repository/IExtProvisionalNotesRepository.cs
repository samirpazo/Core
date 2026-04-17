using SunExpert.ExternalTrade.Domain.Filter;

namespace SunExpert.ExternalTrade.RepositoryInterface.Repository
{
    //internal interface IExtProvisionalNotesRepository
    public partial interface IExternalTradeRepository
    {
        #region Dar de baja a las notas provicionales
        void ExtProvisionalNotes_U(ExtProvisionalNoteFilter fil);
        #endregion
    }
}
