using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        #region Paginación
        public DataTableAdapter TicTask_P(DataTableRequest dt)
        {
            return _DbContext.TicTask_P(dt);
        }
        #endregion

        #region Listar tarea por estado
        public List<TicStatusTrelloCE> TicStatusTrello_List(TicProjectCE obj)
        {
            return _DbContext.TicStatusTrello_List(obj);
        }
        #endregion

        #region Personal de TI
        public List<TicWorkerCE> TicPerson_SearchByArea(TicTaskFilter obj)
        {
            return _DbContext.TicPerson_SearchByArea(obj);
        }
        #endregion
        #region Listado de proyectos
        public List<TicTileProyectCE> TicProyect_SearchByArea(TicTaskFilter obj)
        {
            return _DbContext.TicProyect_SearchByArea(obj);
        }
        #region search areaname
        public List<GenAreaCE> area_SearchByAreaName(GenAreaFilter obj)
        {
            return _DbContext.area_SearchByAreaName(obj);
        }
        #endregion 
        #endregion
        #region tickets por mes
        public TicTaskCE TicTask_TicketByMonth(TicTaskFilter obj)
        {
            return _DbContext.TicTask_TicketByMonth(obj);
        }
        #endregion

        #region tickets por responsable
        public List<TicTaskCE> TicTask_ByResponsible(TicTaskFilter obj)
        {
            return _DbContext.TicTask_ByResponsible(obj);
        }
        #endregion

        #region tickets por area
        public List<TicTaskCE> TicTask_ByArea(TicTaskFilter obj)
        {
            return _DbContext.TicTask_ByArea(obj);
        }
        #endregion  

        #region tickets Summary
        public List<TicTaskCE> TicTaskSummary(TicTaskFilter obj)
        {
            return _DbContext.TicTaskSummary(obj);
        }
        #endregion

        #region tickets de los ultimos 6 meses
        public List<TicTaskCE> TicTask_LastMonth(TicTaskFilter obj)
        {
            return _DbContext.TicTask_LastMonth(obj);
        }
        #endregion

        public List<TictaskProyectTarget> TicTaskTarget_byProyect(TictaskProyectTarget obj)
        {
            return _DbContext.TicTaskTarget_byProyect(obj);
        }
        public List<TicTaskCondition> TicCondition_byTask(TicTaskCondition obj)
        {
            return _DbContext.TicCondition_byTask(obj);
        }
        public List<TicTaskConditionCE> TicTaskCondition_Task(TicTaskConditionCE obj)
        {
            return _DbContext.TicTaskCondition_Task(obj);
        }
        public List<TicTaskCE> TicTask_byTskStatus(TicTaskCE obj)
        {
            return _DbContext.TicTask_byTskStatus(obj);
        }
        public List<TicTaskUnloadExcelCE> TicTaskGeneralSummary(TicTaskFilter obj)
        {
            return _DbContext.TicTaskGeneralSummary(obj);
        }

        public List<TicTaskCE> TicTaskHistory_L(TicTaskCE obj)
        {
            return _DbContext.TicTaskHistory_L(obj);
        }
        public TicTaskCE TicTask_Transfer(TicTaskCE obj)
        {
            return _DbContext.TicTask_Transfer(obj);
        }

        public List<TicTaskCE> TicTask_SubTasksByParent(TicTaskCE obj)
        {
            return _DbContext.TicTask_SubTasksByParent(obj);
        }

    }
}
