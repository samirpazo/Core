using SunExpert.Framework.Sql;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        #region UserOption
        public SecUserOptionCE SecUserOption(int usrID, int optID)
        {
            SecUserOptionCE obj = null;
            var reader = SqlHelper.ExecuteDataReader(this
              , "SecUserOption_S"
              , SqlHelper.SqlParameter("UsrID", usrID)
              , SqlHelper.SqlParameter("OptID", optID)
              );

            if (reader.HasRows)
                obj = ObjContext.Translate<SecUserOptionCE>(reader).FirstOrDefault();

            if (obj != null)
            {
                reader.NextResult();
                obj.SecUserOptionLevel = ObjContext.Translate<SecUserOptionLevelCE>(reader).ToList();

                reader.NextResult();
                obj.SecUserOptionTransaction = ObjContext.Translate<SecUserOptionTransactionCE>(reader).ToList();

                reader.NextResult();
                obj.SecUserOptionSpecialPermission = ObjContext.Translate<SecUserOptionSpecialPermissionCE>(reader).ToList();

                reader.NextResult();
                obj.SecUserOptionArea = ObjContext.Translate<SecUserOptionAreaCE>(reader).ToList();

                reader.NextResult();
                obj.SecUserOptionPayroll = ObjContext.Translate<SecUserOptionPayrollCE>(reader).ToList();
            }
            return obj;
        }
        public List<SecUserOption> SecUserOptionsByUser(int usrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "SecUserOption_User"
               , SqlHelper.SqlParameter("UsrID", usrID)

           );

            List<SecUserOption> usr = ObjContext.Translate<SecUserOption>(reader).ToList();
            return usr;
        }

        public void SecUserOptionCopy(int usrID, string usrs, int update)
        {
            SqlHelper.ExecuteSqlCommand(this
               , "SecUserOption_Copy"
               , SqlHelper.SqlParameter("UsrID", usrID)
                 , SqlHelper.SqlParameter("Users", usrs)
                   , SqlHelper.SqlParameter("UsrUpdate", update)
           );


        }


        public void SecUser_SaveSignature(SecUser Usr)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SecUser_SaveSignature",
                    SqlHelper.SqlParameter("UsrID", Usr.UsrID),
                    SqlHelper.SqlParameter("SignatureBase64", Usr.SignatureBase64)
                );

                // Solo cerramos reader, no necesitamos leer datos
                reader.Close();
            }
            catch (SqlException ex)
            {
                // Captura el RAISERROR
                Console.WriteLine("Error del SP: " + ex.Message);
                throw;
            }
        }

        #endregion
    }
}
