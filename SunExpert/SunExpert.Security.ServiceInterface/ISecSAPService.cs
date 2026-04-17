using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        #region SecSAP

        SecUserSAPCE SecUserSAPCE(SecUserSAPCE obj);
        SecUserSAPCE SecUserSAPCEByUser(SecUserSAPCE obj);
        List<SecUserSAPCE> SecSAPList();
        List<SecUserListSAPCE> ListUsers();
        List<SecUserSAPCE> SecSAPListLocked();
        Task<bool> SecSAPChangePassword(SecUserSAPCE obj);
        void SecSAPEnableUser(string userCode, string UssIP, int UsrUpdateID);
        void ToggleUserSap(string userCode, string UssIP, string Locked, int UsrUpdateID);
        void ToggleUser(SecUserSunExpertCE obj, int requestID);
        void SecSAPMustChangePassword(string userCode);
        SecUserSAP SecUserSAPInsert(SecUserSAPCE obj, int usrCreate);
        Task<SecUserSAP> SecUserSAPInsert(SecUserSAPCE obj, int usrCreate, bool serviceLayer);
        SecUserSAP SecUserSAPUpdate(SecUserSAPCE obj, int usrCreate);
        #endregion

        #region SecExchangeRateSAP
        void SecExchangeRateUpdateSAP(DateTime rateDate, string html);
        void SecExchangeRateSaveSAP(DateTime rateDate, decimal rateUSD, decimal rateEUR, decimal rateLIB, decimal rateMXN);
        Task<dynamic> GetExchangeRate();
        #endregion

    }
}
