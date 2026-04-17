using SunExpert.General.Domain;
using SunExpert.General.RepositoryInterface;
using SunExpert.Logger;
using System;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public GenPushNotificationsCollaborator GenPushNotificationsCollaborator_S(GenPushNotificationsCollaborator obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PnotID != 0)
                    {
                        uow.Attach<GenPushNotificationsCollaborator>(obj);
                    }
                    else
                    {
                        uow.Add<GenPushNotificationsCollaborator>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }

        public GenPushNotificationsCollaborator GenPushNotificationsCollaborator_ByDNI(string ColDNI)
        {
            GenPushNotificationsCollaborator dta;
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPushNotificationsCollaborator_ByDNI(ColDNI);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
    }
}
