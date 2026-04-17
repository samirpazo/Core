using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.Utility.ServiceInterface
{
    public partial interface IUtilityService
    {
        #region Paginacion
        DataTableAdapter TltTask_P(DataTableRequest obj);
        #endregion

        #region Guardar
        TltTask TltTask_Save(TltTask obj);
        #endregion

        #region Personal de TI
        List<TltWorkerCE> TltPerson_SearchByArea(TltTaskFilter obj);
        #endregion

        #region listar proeyctos
        List<TltTileProyectCE> TltProyect_SearchByArea(TltTaskFilter obj);
        #endregion

        #region search areanem
        List<GenAreaCE> area_SearchByAreaName(GenAreaFilter obj);
        #endregion

        #region Listar tarea por estado
        List<TltStatusTrelloCE> TltStatusTrello_List(TltProjectCE obj);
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

        List<TltTaskProyectTarget> TltTaskTarget_byProyect(TltTaskProyectTarget obj);
        List<TltTaskCondition> TltCondition_byTask(TltTaskCondition obj);
        TltTaskCondition TltCondition_Save(TltTaskCondition obj);

        List<TltTaskConditionCE> TltTaskCondition_Task(TltTaskConditionCE obj);
        List<TltTaskCE> TltTask_byTskStatus(TltTaskCE obj);

        #region tickets Summary
        List<TltTaskUnloadExcelCE> TltTaskGeneralSummary(TltTaskFilter obj);
        #endregion 

        List<TltTaskCE> TltTaskHistory_L(TltTaskCE obj);
        TltTaskCE TltTask_Transfer(TltTaskCE obj);
    }
}
