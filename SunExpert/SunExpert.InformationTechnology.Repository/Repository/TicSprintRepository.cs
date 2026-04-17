using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        #region Sprint
        public DataTableAdapter TicSprint_P(DataTableRequest dt)
        {
            return _DbContext.TicSprint_P(dt);
        }

        public List<TicSprintCE> TicSprint_L(TicSprintFilter obj)
        {
            return _DbContext.TicSprint_L(obj);
        }

        public TicSprintCE TicSprint_Activate(int TspID, int UsrID)
        {
            return _DbContext.TicSprint_Activate(TspID, UsrID);
        }

        public TicSprintCE TicSprint_Complete(int TspID, int UsrID)
        {
            return _DbContext.TicSprint_Complete(TspID, UsrID);
        }
        public TicTaskBacklogCE TicTask_AssignTask(int TskID, int TspID, int UsrID)
        {
            return _DbContext.TicTask_AssignTask(TskID, TspID, UsrID);
        }

        public TicTaskBacklogCE TicTask_RemoveTask(TicSprintTask obj, int UsrID)
        {
            return _DbContext.TicTask_RemoveTask(obj, UsrID);
        }

        public List<TicTaskBacklogCE> TicTask_GetTasksBySprint(TicSprintFilter obj)
        {
            return _DbContext.TicTask_GetTasksBySprint(obj);
        }

        public List<TicSprintcolumns> TicSprint_GetBoardColumns()
        {
            return _DbContext.TicSprint_GetBoardColumns();
        }
        #endregion
    }
}
