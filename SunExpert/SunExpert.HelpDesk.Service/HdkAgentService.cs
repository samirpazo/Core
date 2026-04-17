using System;
using System.Collections.Generic;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Entity;
using SunExpert.HelpDesk.Domain.Filter;
using SunExpert.HelpDesk.Domain.IRepository;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.HelpDesk.Service
{
    public partial class HelpDeskService
    {

        #region Paginacion
        public DataTableAdapter HdkAgent_P(DataTableRequest dt)
        {
            using (IHelpDeskUow uow = GetUowInstance())
            {
                try
                {
                    return uow.HelpDeskRepository.HdkAgent_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Listar
        public List<HdkAgentCE> HdkAgent_List(HdkAgentFilter obj)
        {
            using (IHelpDeskUow uow = GetUowInstance())
            {
                try
                {
                    return uow.HelpDeskRepository.HdkAgent_List(obj);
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
        public HdkAgent HdkAgent_Save(HdkAgent obj)
        {
            using (IHelpDeskUow uow = GetUowInstance())
            {
                try
                {
                    if (obj.AgeID != 0)
                    {
                        uow.HelpDeskRepository.Attach<HdkAgent>(obj);
                    }
                    else
                    {
                        uow.HelpDeskRepository.Add<HdkAgent>(obj);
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

    }
}
