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
        public DataTableAdapter HdkHelpSubject_P(DataTableRequest dt)
        {
            using (IHelpDeskUow uow = GetUowInstance())
            {
                try
                {
                    return uow.HelpDeskRepository.HdkHelpSubject_P(dt);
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
        public List<HdkHelpSubjectCE> HdkHelpSubject_List(HdkHelpSubjectFilter obj)
        {
            using (IHelpDeskUow uow = GetUowInstance())
            {
                try
                {
                    return uow.HelpDeskRepository.HdkHelpSubject_List(obj);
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
        public HdkHelpSubject HdkHelpSubject_Save(HdkHelpSubject obj)
        {
            using (IHelpDeskUow uow = GetUowInstance())
            {
                try
                {
                    if (obj.HpcID != 0)
                    {
                        uow.HelpDeskRepository.Attach<HdkHelpSubject>(obj);
                    }
                    else
                    {
                        uow.HelpDeskRepository.Add<HdkHelpSubject>(obj);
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
