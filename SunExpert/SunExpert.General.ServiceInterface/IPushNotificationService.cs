using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        void PushNotification_Register(PushNotification obj);
    }
}
