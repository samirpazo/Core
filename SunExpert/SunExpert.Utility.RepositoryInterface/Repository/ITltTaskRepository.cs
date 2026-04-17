using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.Utility.RepositoryInterface.Repository
{
    public partial interface IUtilityRepository
    {
        #region Paginacion
        DataTableAdapter TltTask_P(DataTableRequest obj);
        #endregion

        #region Listar tarea por estado
        List<TltStatusTrelloCE> TltStatusTrello_List(TltProjectCE PrjID);
        #endregion

        #region Personal de TI
        List<TltWorkerCE> TltPerson_SearchByArea(TltTaskFilter obj);
        #endregion

        #region Listado de proyectos 
        List<TltTileProyectCE> TltProyect_SearchByArea(TltTaskFilter obj);
        #endregion

        #region search areaname
        List<GenAreaCE> area_SearchByAreaName(GenAreaFilter obj);
        #endregion

        #region tickets por mes
        TltTaskCE TltTask_TicketByMonth(TltTaskFilter obj);
        #endregion

        #region tickets por responsable
        List<TltTaskCE> TltTask_ByResponsible(TltTaskFilter obj);
        #endregion

        #region tickets por area
        List<TltTaskCE> TltTask_ByArea(TltTaskFilter obj);
        #endregion  

        #region tickets Summary
        List<TltTaskCE> TltTaskSummary(TltTaskFilter obj);
        #endregion

        #region tickets de los ultimos 6 meses
        List<TltTaskCE> TltTask_LastMonth(TltTaskFilter obj);
        #endregion

        #region ticketsTarget por proyect
        List<TltTaskProyectTarget> TltTaskTarget_byProyect(TltTaskProyectTarget obj);
        #endregion

        #region condiiton list task
        List<TltTaskCondition> TltCondition_byTask(TltTaskCondition obj);
        #endregion

        List<TltTaskConditionCE> TltTaskCondition_Task(TltTaskConditionCE obj);
        List<TltTaskCE> TltTask_byTskStatus(TltTaskCE obj);
        List<TltTaskUnloadExcelCE> TltTaskGeneralSummary(TltTaskFilter obj);
        List<TltTaskCE> TltTaskHistory_L(TltTaskCE obj);
        TltTaskCE TltTask_Transfer(TltTaskCE obj);
    }
}
