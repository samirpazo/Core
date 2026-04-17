using SunExpert.ExternalTrade.Domain.Filter;
using SunExpert.Framework.Sql;

namespace SunExpert.ExternalTrade.Repository
{
    //internal class ExtProvisionalNotesContext
    public partial class ExternalTradeContext
    {

        #region Dar de baja a las notas provicionales
        public void ExtProvisionalNotes_U(ExtProvisionalNoteFilter fil)
        {
            SqlHelper.ExecuteSqlCommand(
                    this
                    , "ExtProvisionalNotes_U"
                    , SqlHelper.SqlParameter("Xstate", fil.Xstate)
                );
        }
        #endregion

    }
}
