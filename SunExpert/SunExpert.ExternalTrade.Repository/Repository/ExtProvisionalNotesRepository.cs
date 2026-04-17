using SunExpert.ExternalTrade.Domain.Filter;

namespace SunExpert.ExternalTrade.Repository
{
    //internal class ExtProvisionalNotesRepository
    public partial class ExternalTradeRepository
    {
        #region Dar de baja a las notas provicionales
        public void ExtProvisionalNotes_U(ExtProvisionalNoteFilter fil)
        {
            _DbContext.ExtProvisionalNotes_U(fil);
        }
        #endregion
    }
}
