using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using System.Web;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        #region SecApplication
        SecApplicationUserCE ValidateLogin(string usrName, string usrPassword);
        SecApplicationCollaboratorCE ValidateCollaboratorLogin(string dni, string pin);
        SecApplicationValidateContractCodeCE ApplicationValidateContractCode(SecApplicationValidateContractCode obj);
        SecApplicationValidateVersionCheckCE ApplicationValidateVersionCheck(SecApplicationValidateVersionCheck obj);
        void ApplicationCollaboratorRegister(SecApplicationCollaboratorRegister obj);
        SecApplicationCollaboratorCE GetVerifiedCollaborator(string dni);
        SecApplicationCollaboratorRegisterCE GetApplicationVerifiedCollaboratorRegister(string dni);
        SecApplicationUserOptionAllowCE GetApplicationUserOptionAllow(string optCode, int usrID);
        object GetApplicationUserInitialize(int usrID,bool showMobile);
        object GetApplicationCollaboratorInitialize(int colID);
        void ValidateLoginAudit(HttpContext httpContext, byte type, SecApplicationUserCE usr, string token);
        void ValidateCollaboratorLoginAudit(HttpContext httpContext, byte type, SecApplicationCollaboratorCE usr, string token);
        #endregion

        #region GenPerson
        GenPersonCE GenPersonCEByUserInfo(int usrID);
        #endregion

        SecApplicationCustomerCE ValidateCustomerLogin(string usrName, string usrPassword);
        SecApplicationValidateMaintenance ApplicationValidateMaintenance();
        SecUtilitiesRegistrationCE SecValidateUtilities(SecValidateUtilities obj);
        SecUtilitiesRegistration SecUtilitiesRegistration_S(SecUtilitiesRegistration obj);
        SecUtilitiesRegistrationCE GetRegistrationByToken(string token);

        void ValidateCustomerLoginAudit(HttpContext httpContext, byte type, SecApplicationCustomerCE usr, string token);

    }
}
