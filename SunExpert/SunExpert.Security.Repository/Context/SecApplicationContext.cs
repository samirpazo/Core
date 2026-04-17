using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {

        #region SecApplicationUserCE
        public SecApplicationUserCE SecApplicationUserCEByLogin(string usrName, string usrPassword)
        {
            SecApplicationUserCE obj;

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApplicationUserCE_Login"
                , SqlHelper.SqlParameter("UsrName", usrName)
                , SqlHelper.SqlParameter("UsrPassword", usrPassword));

            obj = ObjContext.Translate<SecApplicationUserCE>(reader).FirstOrDefault();

            return obj;
        }

        public SecApplicationCollaboratorCE GetVerifiedCollaborator(string dni)
        {
            SecApplicationCollaboratorCE obj;

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApplicationVerifiedCollaborator"
                , SqlHelper.SqlParameter("Dni", dni));
            obj = ObjContext.Translate<SecApplicationCollaboratorCE>(reader).FirstOrDefault();

            return obj;
        }

        public SecApplicationCollaboratorRegisterCE GetApplicationVerifiedCollaboratorRegister(string dni)
        {
            SecApplicationCollaboratorRegisterCE obj;

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApplicationVerifiedCollaboratorRegister"
                , SqlHelper.SqlParameter("Dni", dni));
            obj = ObjContext.Translate<SecApplicationCollaboratorRegisterCE>(reader).FirstOrDefault();

            return obj;
        }

        public SecApplicationCollaboratorCE SecApplicationCollaboratorCEByLogin(string dni, string pin)
        {
            SecApplicationCollaboratorCE obj;

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApplicationCollaboratorCE_Login"
                , SqlHelper.SqlParameter("ColDNI", dni)
                , SqlHelper.SqlParameter("ColPIN", pin));

            obj = ObjContext.Translate<SecApplicationCollaboratorCE>(reader).FirstOrDefault();

            return obj;
        }

        public SecApplicationValidateContractCodeCE ApplicationValidateContractCode(SecApplicationValidateContractCode obj)
        {
            SecApplicationValidateContractCodeCE objR;

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApplicationValidateContractCode_Validated"
                , SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber)
                , SqlHelper.SqlParameter("ContractCode", obj.ContractCode));

            objR = ObjContext.Translate<SecApplicationValidateContractCodeCE>(reader).FirstOrDefault();

            return objR;
        }
        
        public SecApplicationValidateVersionCheckCE ApplicationValidateVersionCheck(SecApplicationValidateVersionCheck obj)
        {
            SecApplicationValidateVersionCheckCE objR;

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApplicationValidateVersionCheck"
                , SqlHelper.SqlParameter("Platform", obj.Platform));

            objR = ObjContext.Translate<SecApplicationValidateVersionCheckCE>(reader).FirstOrDefault();

            return objR;
        }

        public SecApplicationValidateMaintenance ApplicationValidateMaintenance()
        {
            SecApplicationValidateMaintenance objR;

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApplicationValidateMaintenance");

            objR = ObjContext.Translate<SecApplicationValidateMaintenance>(reader).FirstOrDefault();

            return objR;
        }
        public SecUtilitiesRegistrationCE SecValidateUtilities(SecValidateUtilities obj)
        {
            SecUtilitiesRegistrationCE objR = null;

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecUtilitiesRegistration_GetByPerson"
                , SqlHelper.SqlParameter("TypePersonDocument", obj.TypePersonDocument)
                , SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber)
                , SqlHelper.SqlParameter("PrsDniCheckDigit", obj.PrsDniCheckDigit)
                , SqlHelper.SqlParameter("SurPeriod", obj.SurPeriod)
                , SqlHelper.SqlParameter("NtpBirthDate", obj.NtpBirthDate));

            objR = ObjContext.Translate<SecUtilitiesRegistrationCE>(reader).FirstOrDefault();

            return objR;
        }

        public SecUtilitiesRegistrationCE GetRegistrationByToken(string token)
        {
            SecUtilitiesRegistrationCE objR = null;

            var reader = SqlHelper.ExecuteDataReader(this
                , "GetRegistrationByToken"
                , SqlHelper.SqlParameter("token", token)
             );

            objR = ObjContext.Translate<SecUtilitiesRegistrationCE>(reader).FirstOrDefault();

            return objR;
        }

        public void ApplicationCollaboratorRegister(SecApplicationCollaboratorRegister obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApplicationCollaboratorCE_Register"
                , SqlHelper.SqlParameter("ColDNI", obj.ColDNI)
                , SqlHelper.SqlParameter("ColPIN", obj.ColPIN));
        }

        public SecApplicationUserOptionAllowCE SecApplicationUserOptionAllowByOption(string optCode, int usrID)
        {
            SecApplicationUserOptionAllowCE obj;

            var reader = SqlHelper.ExecuteDataReader(this
                  , "SecApplicationUserOptionAllowCE_ByOption"
                  , SqlHelper.SqlParameter("OptCode", optCode)
                  , SqlHelper.SqlParameter("UsrID", usrID));


            obj = ObjContext.Translate<SecApplicationUserOptionAllowCE>(reader).FirstOrDefault();

            reader.NextResult();

            obj.AreasAllow = ObjContext.Translate<GenAreaCE>(reader).ToList();

            reader.NextResult();

            obj.PayrollsAllow = ObjContext.Translate<SecApplicationUserPayrollCE>(reader).ToList();

            reader.NextResult();

            obj.SpecialPermissionAllow = ObjContext.Translate<SecOptionSpecialPermissionCE>(reader).ToList();

            reader.NextResult();

            obj.Alerts = ObjContext.Translate<SecAlertCE>(reader).ToList();

            return obj;
        }

        #endregion

        public SecApplicationCustomerCE SecApplicationCustomerCEByLogin(string usrName, string usrPassword)
        {
            SecApplicationCustomerCE obj;

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApplicationCustomerCE_Login"
                , SqlHelper.SqlParameter("CusName", usrName)
                , SqlHelper.SqlParameter("CusPassword", usrPassword));

            obj = ObjContext.Translate<SecApplicationCustomerCE>(reader).FirstOrDefault();

            return obj;
        }
    }
}

