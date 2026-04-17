using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.Domain.Entity;

namespace SunExpert.Security.ServiceInterface
{
    //internal interface ISecDesktopNotificationService
    public partial interface ISecurityService
    {
        DataTableAdapter SecDesktopNotificationByPagination(DataTableRequest dt);
        List<SecDesktopNotificationCE> SecDesktopNotificationCE_L(SecDesktopNotificationCE obj);

        SecDesktopNotification SecDesktopNotificationInsert(SecDesktopNotification usr);
        SecDesktopNotification SecDesktopNotificationUpdate(SecDesktopNotification obj);
    }
}
