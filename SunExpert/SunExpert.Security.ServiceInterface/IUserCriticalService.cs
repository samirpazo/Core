using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Entity;

namespace SunExpert.Security.ServiceInterface
{
    //internal interface ISecDesktopNotificationService
    public partial interface ISecurityService
    {
        List<FacialReconognitionCE> FacialReconognition_L(int areID);
    }
}
