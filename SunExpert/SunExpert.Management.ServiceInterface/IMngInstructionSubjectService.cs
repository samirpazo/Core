using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        #region MngInstructionSubject
        DataTableAdapter MngInstructionSubjectByPagination(DataTableRequest dt);
        MngInstructionSubject MngInstructionSubjectInsert(MngInstructionSubject iss, int usrCreate);
        MngInstructionSubject MngInstructionSubjectUpdate(MngInstructionSubject iss, int usrUpdate);
        List<MngInstructionSubjectCE> MngInstructionSubjectByList(MngInstructionSubjectCE obj);
        #endregion
    }
}
