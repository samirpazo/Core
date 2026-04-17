using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        DataTableAdapter SecUsersByPagination(DataTableRequest dt);
        SecUser SecUserInsert(SecUser usr, int usrCreate);
        SecUser SecUserUpdate(SecUser usr, int usrUpdate);

        SecUserOptionCE SecUserOption(int usrID, int optID);
        List<SecUserOption> SecUserOptions(int usrID);
        List<SecUserOption> SecUserOptionSave(List<SecUserOption> obj, int usrCreate);
        void SecUserOptionCopy(int usrID, List<SecUserCE> usrs, int usrUpdate);
        void SecUser_SaveSignature(SecUser Usr);

    }
}
