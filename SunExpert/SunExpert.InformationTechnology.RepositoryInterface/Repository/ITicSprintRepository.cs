using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region Sprint
        DataTableAdapter TicSprint_P(DataTableRequest obj);
        List<TicSprintCE> TicSprint_L(TicSprintFilter obj);
        TicSprintCE TicSprint_Activate(int TspID, int UsrID);
        TicSprintCE TicSprint_Complete(int TspID, int UsrID);
        TicTaskBacklogCE TicTask_AssignTask(int TskID, int TspID, int UsrID);
        TicTaskBacklogCE TicTask_RemoveTask(TicSprintTask obj, int UsrID);
        List<TicTaskBacklogCE> TicTask_GetTasksBySprint(TicSprintFilter obj);
        List<TicSprintcolumns> TicSprint_GetBoardColumns();

        #endregion
    }
}
