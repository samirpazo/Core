using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Service
{
    public partial class GeneralService : IGeneralService
    {
        public void PushNotification_Register(PushNotification obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.GeneralRepository.PushNotification_Register(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
