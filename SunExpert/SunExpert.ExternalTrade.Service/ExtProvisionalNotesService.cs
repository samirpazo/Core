using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.Domain.Filter;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.ExternalTrade.Service
{
    //internal class ExtProvisionalNotesService
    public partial class ExternalTradeService
    {
        public bool ExtProvisionalNotes_save(List<ExtProvisionalNotes> obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    ExtProvisionalNoteFilter fil = new ExtProvisionalNoteFilter();
                    fil.Xstate = 1;
                    this.ExtProvisionalNotes_U(fil);

                    uow.ExternalTradeRepository.Add<ExtProvisionalNotes>(obj);


                    uow.SaveChanges();
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return true;
        }


        #region Dar de baja a las notas provicionales
        public void ExtProvisionalNotes_U(ExtProvisionalNoteFilter fil)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.ExternalTradeRepository.ExtProvisionalNotes_U(fil);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}
