using System;
using System.Collections.Generic;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Repository
{
    public partial class SecurityRepository : RepositoryDev, ISecurityRepository
    {
        #region Variables
        protected SecurityContext _DbContext;
        #endregion

        #region Constructor
        public SecurityRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (SecurityContext)context;
        }

        #endregion

        #region SecAlert
        public SecTransactionCE SecTransaction_ByAlert(SecAlertCE obj)
        {
            return _DbContext.SecTransaction_ByAlert(obj);
        }
        public DataTableAdapter SecAlert_P(DataTableRequest obj)
        {
            return _DbContext.SecAlert_P(obj);
        }
        public void SecAlert_Check()
        {
            _DbContext.SecAlert_Check();
        }
        public SecAlertCE SecApprovalTransactionApproved(SecApprovalTransactionCE obj)
        {
            return _DbContext.SecApprovalTransactionApproved(obj);
        }
        #endregion
        #region SecApplication
        public SecApplicationUserCE SecApplicationUserCEByLogin(string usrName, string usrPassword)
        {
            return _DbContext.SecApplicationUserCEByLogin(usrName, usrPassword);
        }

        public SecApplicationCollaboratorCE GetVerifiedCollaborator(string dni)
        {
            return _DbContext.GetVerifiedCollaborator(dni);
        }
        
        public SecApplicationCollaboratorRegisterCE GetApplicationVerifiedCollaboratorRegister(string dni)
        {
            return _DbContext.GetApplicationVerifiedCollaboratorRegister(dni);
        }

        public SecApplicationCollaboratorCE SecApplicationCollaboratorCEByLogin(string dni, string pin)
        {
            return _DbContext.SecApplicationCollaboratorCEByLogin(dni, pin);
        }

        public SecApplicationValidateContractCodeCE ApplicationValidateContractCode(SecApplicationValidateContractCode obj)
        {
            return _DbContext.ApplicationValidateContractCode(obj);
        }
        
        public SecApplicationValidateVersionCheckCE ApplicationValidateVersionCheck(SecApplicationValidateVersionCheck obj)
        {
            return _DbContext.ApplicationValidateVersionCheck(obj);
        }

        public void ApplicationCollaboratorRegister(SecApplicationCollaboratorRegister obj)
        {
            _DbContext.ApplicationCollaboratorRegister(obj);
        }

        public SecApplicationUserOptionAllowCE SecApplicationUserOptionAllowByOption(string optCode, int usrID)
        {
            return _DbContext.SecApplicationUserOptionAllowByOption(optCode, usrID);
        }

        #endregion

        #region SecOption
        public SecOption SecOption(int optID)
        {
            return _DbContext.SecOption(optID);
        }
        public List<SecOption> SecOptions(byte secStatus)
        {
            return _DbContext.SecOptions(secStatus);
        }
        public List<SecOption> SecOptionsByUserMenu(int usrID,bool showMobile)
        {
            return _DbContext.SecOptionsByUserMenu(usrID, showMobile);
        }
        //public List<SecOption> SecOptionsByCollaboratorMenu(int colID)
        //{
        //    return _DbContext.SecOptionsByCollaboratorMenu(colID);
        //}
        #endregion

        #region GenPerson
        public GenPersonCE GenPersonCEByUserInfo(int usrID)
        {
            return _DbContext.GenPersonCEByUserInfo(usrID);
        }

        public GenPersonCE GenPersonCEByCollaboratorInfo(int colID)
        {
            return _DbContext.GenPersonCEByCollaboratorInfo(colID);
        }
        #endregion

        #region SecUser
        public SecUser SecUser(int usrID)
        {
            return _DbContext.SecUser(usrID);
        }
        public DataTableAdapter SecUsersByPagination(DataTableRequest dt)
        {
            return _DbContext.SecUsersByPagination(dt);
        }
        #endregion

        #region SecUserOption
        public SecUserOptionCE SecUserOption(int usrID, int optID)
        {
            return _DbContext.SecUserOption(usrID, optID);
        }
        public List<SecUserOption> SecUserOptionsByUser(int usrID)
        {
            return _DbContext.SecUserOptionsByUser(usrID);
        }
        public void SecUserOptionCopy(int usrID, string usrs, int update)
        {
            _DbContext.SecUserOptionCopy(usrID, usrs, update);
        }

        public void SecUser_SaveSignature(SecUser Usr)
        {
            _DbContext.SecUser_SaveSignature(Usr);
        }
       


        #endregion

        #region SecSAP
        public SecUserSAPCE SecUserSAPCEByUser(SecUserSAPCE obj)
        {
            return _DbContext.SecUserSAPCEByUser(obj);
        }
        //public SecUserSAPCE SecUserSAPCEByCollaborator(SecUserSAPCE obj)
        //{
        //    return _DbContext.SecUserSAPCEByCollaborator(obj);
        //}
        public SecUserSAPCE SecUserSAPCE(SecUserSAPCE obj)
        {
            return _DbContext.SecUserSAPCE(obj);
        }
        public List<SecUserSAPCE> SecSAPList()
        {
            return _DbContext.SecSAPList();
        }
        public List<SecUserListSAPCE> ListUsers()
        {
            return _DbContext.ListUsers();
        }
        public List<SecUserSAPCE> SecSAPListLocked()
        {
            return _DbContext.SecSAPListLocked();
        }
        public void SecSAPEnableUser(string userCode, string UssIP, int UsrUpdateID)
        {
            _DbContext.SecSAPEnableUser(userCode, UssIP, UsrUpdateID);
        }
        public void ToggleUserSap(string userCode, string UssIP, string Locked, int UsrUpdateID)
        {
            _DbContext.ToggleUserSap(userCode, UssIP, Locked, UsrUpdateID);
        }
        public void ToggleUser(SecUserSunExpertCE obj, int UsrUpdateID)
        {
            _DbContext.ToggleUser(obj, UsrUpdateID);
        }
        public void SecSAPMustChangePassword(string userCode)
        {
            _DbContext.SecSAPMustChangePassword(userCode);
        }
        #endregion

        #region SecExchangeRate
        public void SecExchangeRateCEBySaveSAP(DateTime rateDate, decimal rateUSD, decimal rateEUR, decimal rateLIB, decimal rateMXN)
        {
            _DbContext.SecExchangeRateCEBySaveSAP(rateDate, rateUSD, rateEUR, rateLIB, rateMXN);
        }
        #endregion

        #region SecServiceControl
        public SecServiceControl SecServiceControlByEnabledExecute(SecServiceControl obj)
        {
            return _DbContext.SecServiceControlByEnabledExecute(obj);
        }
        #endregion

        #region UserOtherApplication  
        public void SecUserCEByOtherApplication(SecUserCE obj)
        {
            _DbContext.SecUserCEByOtherApplication(obj);
        }
        public List<SecUserCE> SecUserCEListByOtherApplication(SecUserCE obj)
        {
            return _DbContext.SecUserCEListByOtherApplication(obj);
        }
        #endregion

        #region UserConfiguration
        public SecUserConfigurationCE SecConfigurationUser(int usrID)
        {
            return _DbContext.SecUserConfiguration(usrID);
        }
        public SecUserConfigurationCE SecConfigurationCollaborator(int colID)
        {
            return _DbContext.SecCollaboratorConfiguration(colID);
        }
        #endregion

        #region ApprovalCircuit
        public DataTableAdapter SecApprovalCircuitByPagination(DataTableRequest dt)
        {
            return _DbContext.SecApprovalCircuitByPagination(dt);
        }
        public DataTableAdapter SecApprovalCircuitByPosition_P(DataTableRequest dt)
        {
            return _DbContext.SecApprovalCircuitByPosition_P(dt);
        }
        public DataTableAdapter SecApprovalTermsByPagination(DataTableRequest dt)
        {
            return _DbContext.SecApprovalTermsByPagination(dt);
        }
        public DataTableAdapter SecApprovalTriggerByPagination(DataTableRequest dt)
        {
            return _DbContext.SecApprovalTriggerByPagination(dt);
        }
        public DataTableAdapter SecApprovalLevelsByPagination(DataTableRequest dt)
        {
            return _DbContext.SecApprovalLevelsByPagination(dt);
        }
        public List<SecApprovalLevelsCE> SecApprovalLevelsByDocument(SecApprovalTransactionCE dt)
        {
            return _DbContext.SecApprovalLevelsByDocument(dt);
        }
        public List<SecApprovalCircuitCE> SecCircuit_ListByTrigger(SecApprovalTransactionCE dt)
        {
            return _DbContext.SecCircuit_ListByTrigger(dt);
        }
        public DataTableAdapter SecApprovalCircuitCE_S(DataTableRequest rq)
        {
            return _DbContext.SecApprovalCircuitCE_S(rq);
        }

        #endregion

        #region DesktopNotification

        public DataTableAdapter SecDesktopNotificationByPagination(DataTableRequest dt)
        {
            return _DbContext.SecDesktopNotificationByPagination(dt);
        }

        public List<SecDesktopNotificationCE> SecDesktopNotificationCE_L(SecDesktopNotificationCE obj)
        {
            return _DbContext.SecDesktopNotificationCE_L(obj);
        }
        #endregion

        #region UserCritical

        public DataTableAdapter HmnAgreementCritical_P(DataTableRequest dt)
        {
            return _DbContext.HmnAgreementCritical_P(dt);
        }
        #endregion

        public List<FacialReconognitionCE> FacialReconognition_L(int areID)
        {
            return _DbContext.FacialReconognition_L(areID);
        }
        public SecApplicationCustomerCE SecApplicationCustomerCEByLogin(string usrName, string usrPassword)
        {
            return _DbContext.SecApplicationCustomerCEByLogin(usrName, usrPassword);
        }
        public SecApplicationValidateMaintenance ApplicationValidateMaintenance()
        {
            return _DbContext.ApplicationValidateMaintenance();
        }
        public SecUtilitiesRegistrationCE SecValidateUtilities(SecValidateUtilities obj)
        {
            return _DbContext.SecValidateUtilities(obj);
        }

        public SecUtilitiesRegistrationCE GetRegistrationByToken(string token)
        {
            return _DbContext.GetRegistrationByToken(token);
        }
    }
}
