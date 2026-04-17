using System;
using System.Collections.Generic;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Entity;
using SunExpert.HelpDesk.Domain.Filter;
using SunExpert.HelpDesk.Domain.IRepository;
using SunExpert.Logger;

namespace SunExpert.HelpDesk.Service
{
    public partial class HelpDeskService
    {
        #region Listar
        public List<HdkTicketCE> HdkTicket_List(HdkTicketFilter obj)
        {
            using (IHelpDeskUow uow = GetUowInstance())
            {
                try
                {
                    return uow.HelpDeskRepository.HdkTicket_List(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Guardar
        public HdkTicket HdkTicket_Save(HdkTicket obj)
        {
            using (IHelpDeskUow uow = GetUowInstance())
            {
                try
                {
                    if (obj.TckID != 0)
                    {
                        uow.HelpDeskRepository.Attach<HdkTicket>(obj);
                    }
                    else
                    {
                        uow.HelpDeskRepository.Add<HdkTicket>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }

                return obj;
            }
        }
        #endregion

        #region Obtener lista de estados en espera, pendiente, desarrollo y pruebas
        public List<HdkStagesKambaCE> HdkStageKamba_List(HdkTicketFilter obj)
        {
            using (IHelpDeskUow uow = GetUowInstance())
            {
                try
                {
                    return uow.HelpDeskRepository.HdkStageKamba_List(obj);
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
