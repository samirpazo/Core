using SunExpert.Framework.Encrypt;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.RepositoryInterface;
using SunExpert.Security.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web;

namespace SunExpert.Security.Service
{
    public partial class SecurityService : ISecurityService
    {
        public SecApplicationUserCE ValidateLogin(string usrName, string usrPassword)
        {
            SecApplicationUserCE obj;

            //string encryptPassword = Encrypter.Encrypt(usrPassword);

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.SecurityRepository.SecApplicationUserCEByLogin(usrName, usrPassword);

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return obj;
        }

        public SecApplicationCollaboratorCE GetVerifiedCollaborator(string dni)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.GetVerifiedCollaborator(dni);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public SecApplicationCollaboratorRegisterCE GetApplicationVerifiedCollaboratorRegister(string dni)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.GetApplicationVerifiedCollaboratorRegister(dni);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public object GetApplicationUserInitialize(int usrID, bool showMobile)
        {
            List<SecOption> options;
            GenPersonCE person;
            SecUserSAPCE sap;
            SecUserConfigurationCE config;
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    person = uow.SecurityRepository.GenPersonCEByUserInfo(usrID);
                    sap = uow.SecurityRepository.SecUserSAPCEByUser(new SecUserSAPCE() { UsrID = usrID });
                    config = uow.SecurityRepository.SecConfigurationUser(usrID);
                    if (sap != null)
                        sap.UssPassword = "";
                    options = uow.SecurityRepository.SecOptionsByUserMenu(usrID, showMobile);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return new { UserMenu = options, User = person, UserSAP = sap, UserConfig = config };
        }
        public SecApplicationUserOptionAllowCE GetApplicationUserOptionAllow(string optID, int usrID)
        {
            SecApplicationUserOptionAllowCE obj = new SecApplicationUserOptionAllowCE();

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.SecurityRepository.SecApplicationUserOptionAllowByOption(optID, usrID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return obj;
        }
        public void ValidateLoginAudit(HttpContext httpContext, byte type, SecApplicationUserCE usr, string token)
        {
            String UsaLocalIPNew = string.Empty;
            IPHostEntry ipEntry = Dns.GetHostEntry(Dns.GetHostName());
            IPAddress[] addr = ipEntry.AddressList;
            for (int i = 0; i < addr.Length; i++)
            {
                UsaLocalIPNew += addr[i].ToString();
            }

            SecUserAudit usa = new SecUserAudit();
            usa.SecToken = token;
            usa.TypeStatus = type;
            usa.UsaHostName = httpContext.Request.UserHostName;
            usa.UsaLocalIP = httpContext.Request.UserHostAddress;
            usa.UsaLocalIPNew = UsaLocalIPNew;
            usa.UsaUsrWindowName = httpContext.Request.LogonUserIdentity.Name;




            if (httpContext.Request.ServerVariables["HTTP_CLIENT_IP"] != null)
            {

                usa.UsaPublicIP = httpContext.Request.ServerVariables["HTTP_CLIENT_IP"].ToString();
            }
            else if (httpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            {
                usa.UsaPublicIP = httpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
            }

            usa.UsaPublicIP = usa.UsaPublicIP ?? "";

            if (type != 1)//intento errado
                usa.UsrID = usr.UsrID;

            usa.UsrName = usr.UsrName;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add(usa);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        // Nuevos métodos para colaboradores
        public SecApplicationCollaboratorCE ValidateCollaboratorLogin(string dni, string pin)
        {
            SecApplicationCollaboratorCE obj;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.SecurityRepository.SecApplicationCollaboratorCEByLogin(dni, pin);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return obj;
        }

        public SecApplicationValidateContractCodeCE ApplicationValidateContractCode(SecApplicationValidateContractCode obj)
        {
            SecApplicationValidateContractCodeCE objR;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    objR = uow.SecurityRepository.ApplicationValidateContractCode(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return objR;
        }

        public SecApplicationValidateVersionCheckCE ApplicationValidateVersionCheck(SecApplicationValidateVersionCheck obj)
        {
            SecApplicationValidateVersionCheckCE objR;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    objR = uow.SecurityRepository.ApplicationValidateVersionCheck(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return objR;
        }

        public void ApplicationCollaboratorRegister(SecApplicationCollaboratorRegister obj)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.SecurityRepository.ApplicationCollaboratorRegister(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public object GetApplicationCollaboratorInitialize(int colID)
        {
            //List<SecOption> options;
            var options = new List<SecOption>();
            GenPersonCE person;
            //SecUserSAPCE sap;
            SecUserSAPCE sap = new SecUserSAPCE();
            SecUserConfigurationCE config = new SecUserConfigurationCE();
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    person = uow.SecurityRepository.GenPersonCEByCollaboratorInfo(colID);
                    //sap = uow.SecurityRepository.SecUserSAPCEByCollaborator(new SecUserSAPCE() { UsrID = colID });
                    //config = uow.SecurityRepository.SecConfigurationCollaborator(colID);
                    //if (sap != null)
                    //    sap.UssPassword = "";
                    //options = uow.SecurityRepository.SecOptionsByCollaboratorMenu(colID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return new { UserMenu = options, User = person, UserSAP = sap, UserConfig = config };
        }

        public void ValidateCollaboratorLoginAudit(HttpContext httpContext, byte type, SecApplicationCollaboratorCE usr, string token)
        {
            String UsaLocalIPNew = string.Empty;
            IPHostEntry ipEntry = Dns.GetHostEntry(Dns.GetHostName());
            IPAddress[] addr = ipEntry.AddressList;
            for (int i = 0; i < addr.Length; i++)
            {
                UsaLocalIPNew += addr[i].ToString();
            }

            SecUserAudit usa = new SecUserAudit();
            usa.SecToken = token;
            usa.TypeStatus = type;
            usa.UsaHostName = httpContext.Request.UserHostName;
            usa.UsaLocalIP = httpContext.Request.UserHostAddress;
            usa.UsaLocalIPNew = UsaLocalIPNew;
            usa.UsaUsrWindowName = httpContext.Request.LogonUserIdentity.Name;
            usa.TypeLogin = type;

            if (httpContext.Request.ServerVariables["HTTP_CLIENT_IP"] != null)
            {
                usa.UsaPublicIP = httpContext.Request.ServerVariables["HTTP_CLIENT_IP"].ToString();
            }
            else if (httpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            {
                usa.UsaPublicIP = httpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
            }

            usa.UsaPublicIP = usa.UsaPublicIP ?? "";

            if (type != 1)//intento errado
                usa.UsrID = usr.ColID;

            usa.UsrName = usr.ColDNI;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add(usa);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public SecApplicationCustomerCE ValidateCustomerLogin(string usrName, string usrPassword)
        {
            SecApplicationCustomerCE obj;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.SecurityRepository.SecApplicationCustomerCEByLogin(usrName, usrPassword);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return obj;
        }
        public SecApplicationValidateMaintenance ApplicationValidateMaintenance()
        {
            SecApplicationValidateMaintenance obj;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.SecurityRepository.ApplicationValidateMaintenance();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return obj;
        }
        public SecUtilitiesRegistrationCE SecValidateUtilities(SecValidateUtilities obj)
        {
            SecUtilitiesRegistrationCE objNew;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    objNew = uow.SecurityRepository.SecValidateUtilities(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return objNew;
        }

        public SecUtilitiesRegistrationCE GetRegistrationByToken(string token)
        {
            SecUtilitiesRegistrationCE objNew;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    objNew = uow.SecurityRepository.GetRegistrationByToken(token);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return objNew;
        }

        public SecUtilitiesRegistration SecUtilitiesRegistration_S(SecUtilitiesRegistration obj)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SurID != 0)
                    {
                        uow.SecurityRepository.Attach<SecUtilitiesRegistration>(obj);
                    }
                    else
                    {
                        uow.SecurityRepository.Add<SecUtilitiesRegistration>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }

                return obj;
            }
        }

        public void ValidateCustomerLoginAudit(HttpContext httpContext, byte type, SecApplicationCustomerCE usr, string token)
        {
            String UsaLocalIPNew = string.Empty;
            IPHostEntry ipEntry = Dns.GetHostEntry(Dns.GetHostName());
            IPAddress[] addr = ipEntry.AddressList;
            for (int i = 0; i < addr.Length; i++)
            {
                UsaLocalIPNew += addr[i].ToString();
            }

            SecUserAudit usa = new SecUserAudit();
            usa.SecToken = token;
            usa.TypeStatus = type;
            usa.UsaHostName = httpContext.Request.UserHostName;
            usa.UsaLocalIP = httpContext.Request.UserHostAddress;
            usa.UsaLocalIPNew = UsaLocalIPNew;
            usa.UsaUsrWindowName = httpContext.Request.LogonUserIdentity.Name;
            usa.TypeLogin = type;

            if (httpContext.Request.ServerVariables["HTTP_CLIENT_IP"] != null)
            {
                usa.UsaPublicIP = httpContext.Request.ServerVariables["HTTP_CLIENT_IP"].ToString();
            }
            else if (httpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            {
                usa.UsaPublicIP = httpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
            }

            usa.UsaPublicIP = usa.UsaPublicIP ?? "";

            if (type != 1)//intento errado
                usa.UsrID = usr.CusID;

            usa.UsrName = usr.CusName;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add(usa);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
