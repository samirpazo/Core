using System;
using System.Collections.Generic;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.RepositoryInterface
{
    public partial interface ISecurityRepository : IRepositoryDev
    {
        #region SecTransaction
        SecTransactionCE SecTransaction_ByAlert(SecAlertCE obj);
        void SecAlert_Check();
        DataTableAdapter SecAlert_P(DataTableRequest dt);
        SecAlertCE SecApprovalTransactionApproved(SecApprovalTransactionCE obj);
        List<SecApprovalCircuitCE> SecCircuit_ListByTrigger(SecApprovalTransactionCE dt);

        #endregion

        #region SecApplication
        SecApplicationUserCE SecApplicationUserCEByLogin(string usrName, string usrPassword);
        SecApplicationCollaboratorCE SecApplicationCollaboratorCEByLogin(string dni, string pin);
        SecApplicationValidateContractCodeCE ApplicationValidateContractCode(SecApplicationValidateContractCode obj);
        SecApplicationValidateVersionCheckCE ApplicationValidateVersionCheck(SecApplicationValidateVersionCheck obj);
        void ApplicationCollaboratorRegister(SecApplicationCollaboratorRegister obj);
        SecApplicationUserOptionAllowCE SecApplicationUserOptionAllowByOption(string optCode, int usrID);
        SecApplicationCollaboratorCE GetVerifiedCollaborator(string dni);
        SecApplicationCollaboratorRegisterCE GetApplicationVerifiedCollaboratorRegister(string dni);
        #endregion

        #region SecOption
        SecOption SecOption(int optID);
        List<SecOption> SecOptions(byte secStatus);
        List<SecOption> SecOptionsByUserMenu(int usrID, bool showMobile); 
        //List<SecOption> SecOptionsByCollaboratorMenu(int colID);
        #endregion

        #region GenPerson
        GenPersonCE GenPersonCEByUserInfo(int usrID);
        GenPersonCE GenPersonCEByCollaboratorInfo(int colID);
        #endregion

        #region SecUser
        SecUser SecUser(int usrID);
        DataTableAdapter SecUsersByPagination(DataTableRequest dt);
        #endregion

        #region SecUserOption
        SecUserOptionCE SecUserOption(int usrID, int optID);
        List<SecUserOption> SecUserOptionsByUser(int usrID);
        void SecUserOptionCopy(int usrID, string usrs, int update);
        void SecUser_SaveSignature(SecUser Usr);

        #endregion

        #region SecSAP
        SecUserSAPCE SecUserSAPCE(SecUserSAPCE obj);
        SecUserSAPCE SecUserSAPCEByUser(SecUserSAPCE obj);
        //SecUserSAPCE SecUserSAPCEByCollaborator(SecUserSAPCE obj);

        List<SecUserSAPCE> SecSAPList();
        List<SecUserListSAPCE> ListUsers();
        List<SecUserSAPCE> SecSAPListLocked();
        void SecSAPEnableUser(string userCode, string UssIP, int UsrUpdateID);
        void ToggleUserSap(string userCode, string UssIP, string Locked, int UsrUpdateID);
        void ToggleUser(SecUserSunExpertCE obj, int UsrUpdateID);
        void SecSAPMustChangePassword(string userCode);
        #endregion

        #region SecExchangeRate
        void SecExchangeRateCEBySaveSAP(DateTime rateDate, decimal rateUSD, decimal rateEUR, decimal rateLIB, decimal rateMXN);
        #endregion

        #region SecServiceControl
        SecServiceControl SecServiceControlByEnabledExecute(SecServiceControl obj);
        #endregion

        #region UserOtherApplication  
        void SecUserCEByOtherApplication(SecUserCE obj);
        List<SecUserCE> SecUserCEListByOtherApplication(SecUserCE obj);
        #endregion
        #region SecConfigurationUser
        SecUserConfigurationCE SecConfigurationUser(int usrID);
        SecUserConfigurationCE SecConfigurationCollaborator(int colID);
        #endregion
        #region ApprovalCircuit
        DataTableAdapter SecApprovalCircuitByPagination(DataTableRequest dt);
        DataTableAdapter SecApprovalTermsByPagination(DataTableRequest dt);
        DataTableAdapter SecApprovalTriggerByPagination(DataTableRequest dt);
        DataTableAdapter SecApprovalLevelsByPagination(DataTableRequest dt);
        List<SecApprovalLevelsCE> SecApprovalLevelsByDocument(SecApprovalTransactionCE obj);
        DataTableAdapter SecApprovalCircuitByPosition_P(DataTableRequest dt);
        DataTableAdapter SecApprovalCircuitCE_S(DataTableRequest rq);
        #endregion


        #region DesktopNotification
        DataTableAdapter SecDesktopNotificationByPagination(DataTableRequest dt);
        List<SecDesktopNotificationCE> SecDesktopNotificationCE_L(SecDesktopNotificationCE obj);
        #endregion

        #region UserCritical
        DataTableAdapter HmnAgreementCritical_P(DataTableRequest dt);
        #endregion

        List<FacialReconognitionCE> FacialReconognition_L(int areID);
        SecApplicationValidateMaintenance ApplicationValidateMaintenance();
        SecUtilitiesRegistrationCE SecValidateUtilities(SecValidateUtilities obj);
        SecUtilitiesRegistrationCE GetRegistrationByToken(string token);
        SecApplicationCustomerCE SecApplicationCustomerCEByLogin(string usrName, string usrPassword);

    }
}
