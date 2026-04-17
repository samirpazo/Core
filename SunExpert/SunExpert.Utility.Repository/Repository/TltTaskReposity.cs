using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityRepository
    {
        #region Paginación
        public DataTableAdapter TltTask_P(DataTableRequest dt)
        {
            return _DbContext.TltTask_P(dt);
        }
        #endregion

        #region Listar tarea por estado
        public List<TltStatusTrelloCE> TltStatusTrello_List(TltProjectCE obj)
        {
            return _DbContext.TltStatusTrello_List(obj);
        }
        #endregion

        #region Personal de TI
        public List<TltWorkerCE> TltPerson_SearchByArea(TltTaskFilter obj)
        {
            return _DbContext.TltPerson_SearchByArea(obj);
        }
        #endregion
        #region Listado de proyectos
        public List<TltTileProyectCE> TltProyect_SearchByArea(TltTaskFilter obj)
        {
            return _DbContext.TltProyect_SearchByArea(obj);
        }
        #region search areaname
        public List<GenAreaCE> area_SearchByAreaName(GenAreaFilter obj)
        {
            return _DbContext.area_SearchByAreaName(obj);
        }
        #endregion 
        #endregion
        #region tickets por mes
        public TltTaskCE TltTask_TicketByMonth(TltTaskFilter obj)
        {
            return _DbContext.TltTask_TicketByMonth(obj);
        }
        #endregion

        #region tickets por responsable
        public List<TltTaskCE> TltTask_ByResponsible(TltTaskFilter obj)
        {
            return _DbContext.TltTask_ByResponsible(obj);
        }
        #endregion

        #region tickets por area
        public List<TltTaskCE> TltTask_ByArea(TltTaskFilter obj)
        {
            return _DbContext.TltTask_ByArea(obj);
        }
        #endregion  

        #region tickets Summary
        public List<TltTaskCE> TltTaskSummary(TltTaskFilter obj)
        {
            return _DbContext.TltTaskSummary(obj);
        }
        #endregion

        #region tickets de los ultimos 6 meses
        public List<TltTaskCE> TltTask_LastMonth(TltTaskFilter obj)
        {
            return _DbContext.TltTask_LastMonth(obj);
        }
        #endregion

        public List<TltTaskProyectTarget> TltTaskTarget_byProyect(TltTaskProyectTarget obj)
        {
            return _DbContext.TltTaskTarget_byProyect(obj);
        }
        public List<TltTaskCondition> TltCondition_byTask(TltTaskCondition obj)
        {
            return _DbContext.TltCondition_byTask(obj);
        }
        public List<TltTaskConditionCE> TltTaskCondition_Task(TltTaskConditionCE obj)
        {
            return _DbContext.TltTaskCondition_Task(obj);
        }
        public List<TltTaskCE> TltTask_byTskStatus(TltTaskCE obj)
        {
            return _DbContext.TltTask_byTskStatus(obj);
        }
        public List<TltTaskUnloadExcelCE> TltTaskGeneralSummary(TltTaskFilter obj)
        {
            return _DbContext.TltTaskGeneralSummary(obj);
        }

        public List<TltTaskCE> TltTaskHistory_L(TltTaskCE obj)
        {
            return _DbContext.TltTaskHistory_L(obj);
        }

        public TltTaskCE TltTask_Transfer(TltTaskCE obj)
        {
            return _DbContext.TltTask_Transfer(obj);
        }
    }
}
