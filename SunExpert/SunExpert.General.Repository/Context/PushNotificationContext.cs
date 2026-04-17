using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region Push Notifications
        
        /// <summary>
        /// Registrar token de push notification
        /// </summary>
        public void PushNotification_Register(PushNotification obj)
        {
            SqlHelper.ExecuteDataReader(
                this,
                "PushNotification_Register",
                SqlHelper.SqlParameter("UsrID", obj.UsrID),
                SqlHelper.SqlParameter("DNI", obj.DNI),
                SqlHelper.SqlParameter("PushToken", obj.PushToken),
                SqlHelper.SqlParameter("Platform", obj.Platform),
                SqlHelper.SqlParameter("IsDevice", obj.IsDevice),
                SqlHelper.SqlParameter("DeviceName", obj.DeviceName),
                SqlHelper.SqlParameter("OsName", obj.OsName),
                SqlHelper.SqlParameter("OsVersion", obj.OsVersion),
                SqlHelper.SqlParameter("ModelName", obj.ModelName),
                SqlHelper.SqlParameter("Brand", obj.Brand),
                SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );
        }
        
        #endregion
    }
}
