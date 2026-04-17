
using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        #region UserSAP
        public SecUserSAPCE SecUserSAPCE(SecUserSAPCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecUserSAPCE_S"
                , SqlHelper.SqlParameter("UssUserCode", obj.UssUserCode)
            );

            SecUserSAPCE usr = ObjContext.Translate<SecUserSAPCE>(reader).FirstOrDefault();

            return usr;
        }

        public SecUserSAPCE SecUserSAPCEByUser(SecUserSAPCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecUserSAPCE_User"
                , SqlHelper.SqlParameter("UsrID", obj.UsrID)
            );

            SecUserSAPCE usr = ObjContext.Translate<SecUserSAPCE>(reader).FirstOrDefault();

            return usr;
        }

        //public SecUserSAPCE SecUserSAPCEByCollaborator(SecUserSAPCE obj)
        //{
        //    var reader = SqlHelper.ExecuteDataReader(this
        //        , "SecUserSAPCE_Collaborator"
        //        , SqlHelper.SqlParameter("UsrID", obj.UsrID)
        //    );

        //    SecUserSAPCE usr = ObjContext.Translate<SecUserSAPCE>(reader).FirstOrDefault();

        //    return usr;
        //}
        public void SecSAPEnableUser(string userCode, string UssIP, int UsrUpdateID)
        {
            var Observation = "Se desbloqueo el Usuario";

            SqlHelper.ExecuteSqlCommand(this
                , "SecSAP_EnableUser"
                , SqlHelper.SqlParameter("UssUserCode", userCode)
                     , SqlHelper.SqlParameter("Locked", 'N')
                     , SqlHelper.SqlParameter("OneChgPwd", 'N')
                     , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
                     , SqlHelper.SqlParameter("Observation", Observation)
                     , SqlHelper.SqlParameter("UssIP", UssIP)
                );
        }
        public void ToggleUserSap(string userCode, string UssIP, string Locked, int UsrUpdateID)
        {
            var Observation = "";

            if (Locked == "Y")
            {
                Observation = "Se Bloqueo el Usuario";
            }
            else
            {
                Observation = "Se desbloqueo el Usuario";
            }

            SqlHelper.ExecuteSqlCommand(this
                , "SecSAP_EnableUser"
                , SqlHelper.SqlParameter("UssUserCode", userCode)
                     , SqlHelper.SqlParameter("Locked", Locked)
                     , SqlHelper.SqlParameter("OneChgPwd", 'N')
                     , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
                     , SqlHelper.SqlParameter("Observation", Observation)
                     , SqlHelper.SqlParameter("UssIP", UssIP)
                );
        }
        public void ToggleUser(SecUserSunExpertCE obj, int UsrUpdateID)
        {
            SqlHelper.ExecuteSqlCommand(this
                , "SecUserSunExpert_T"
                , SqlHelper.SqlParameter("UsrID", obj.UsrID)
                , SqlHelper.SqlParameter("UsrStatus", obj.UsrStatus)
                , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
                );
        }
        public void SecSAPMustChangePassword(string userCode)
        {
            SqlHelper.ExecuteSqlCommand(this
                , "SecSAP_EnableUser"
                , SqlHelper.SqlParameter("UssUserCode", userCode)
                     , SqlHelper.SqlParameter("Locked", 'N')
                 , SqlHelper.SqlParameter("OneChgPwd", 'Y')
                );
        }
        public List<SecUserSAPCE> SecSAPList()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecUserSAPCE_List"
            );

            List<SecUserSAPCE> list = ObjContext.Translate<SecUserSAPCE>(reader).ToList();

            return list;
        }
        public List<SecUserListSAPCE> ListUsers()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "ListUsers_Sistemas"
            );

            List<SecUserListSAPCE> list = ObjContext.Translate<SecUserListSAPCE>(reader).ToList();

            return list;
        }
        public List<SecUserSAPCE> SecSAPListLocked()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecUserSAPCE_List"
                 , SqlHelper.SqlParameter("Locked", 'Y')
            );

            List<SecUserSAPCE> list = ObjContext.Translate<SecUserSAPCE>(reader).ToList();

            return list;
        }
        #endregion

        #region ExchangeRateSAP
        public void SecExchangeRateCEBySaveSAP(DateTime rateDate, decimal rateUSD, decimal rateEUR, decimal rateLIB, decimal rateMXN)
        {
            SqlHelper.ExecuteSqlCommand(this
                , "SecExchangeRateCE_SAP"
                , SqlHelper.SqlParameter("RateDate", rateDate, System.Data.SqlDbType.Date)
                 , SqlHelper.SqlParameter("RateUSD", rateUSD)
                  , SqlHelper.SqlParameter("RateEUR", rateEUR)
                   , SqlHelper.SqlParameter("RateLIB", rateLIB)
                   , SqlHelper.SqlParameter("RateMXN", rateMXN)
            );
        }

        #endregion
    }
}
