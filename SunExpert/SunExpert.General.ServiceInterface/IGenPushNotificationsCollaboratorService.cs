using SunExpert.General.Domain;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        GenPushNotificationsCollaborator GenPushNotificationsCollaborator_S(GenPushNotificationsCollaborator obj);
        GenPushNotificationsCollaborator GenPushNotificationsCollaborator_ByDNI(string ColDNI);
    }
}
