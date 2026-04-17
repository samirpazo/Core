using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {
        #region Paginacion
        DataTableAdapter TicTask_P(DataTableRequest obj);
        #endregion

        #region Guardar
        TicTask TicTask_Save(TicTask obj);
        #endregion

        #region Guardar Masivo
        List<TicTask> TicTask_SaveMassive(List<TicTask> tasks);
        #endregion

        #region Personal de TI
        List<TicWorkerCE> TicPerson_SearchByArea(TicTaskFilter obj);
        #endregion

        #region listar proeyctos
        List<TicTileProyectCE> TicProyect_SearchByArea(TicTaskFilter obj);
        #endregion
        #region search areanem
        List<GenAreaCE> area_SearchByAreaName(GenAreaFilter obj);
        #endregion

        #region Listar tarea por estado
        List<TicStatusTrelloCE> TicStatusTrello_List(TicProjectCE obj);
        #endregion

        #region tickets por mes
        TicTaskCE TicTask_TicketByMonth(TicTaskFilter obj);
        #endregion

        #region tickets por responsable
        List<TicTaskCE> TicTask_ByResponsible(TicTaskFilter obj);
        #endregion

        #region tickets por area
        List<TicTaskCE> TicTask_ByArea(TicTaskFilter obj);
        #endregion  

        #region tickets Summary
        List<TicTaskCE> TicTaskSummary(TicTaskFilter obj);
        #endregion 
        #region tickets de los ultimos 6 meses
        List<TicTaskCE> TicTask_LastMonth(TicTaskFilter obj);
        #endregion

        List<TictaskProyectTarget> TicTaskTarget_byProyect(TictaskProyectTarget obj);
        List<TicTaskCondition> TicCondition_byTask(TicTaskCondition obj);
        TicTaskCondition TicCondition_Save(TicTaskCondition obj);

        List<TicTaskConditionCE> TicTaskCondition_Task(TicTaskConditionCE obj);
        List<TicTaskCE> TicTask_byTskStatus(TicTaskCE obj);
        #region tickets Summary
        List<TicTaskUnloadExcelCE> TicTaskGeneralSummary(TicTaskFilter obj);
        #endregion 

        List<TicTaskCE> TicTaskHistory_L(TicTaskCE obj);
        List<TicTaskCE> TicTask_SubTasksByParent(TicTaskCE obj); 
        TicTaskCE TicTask_Transfer(TicTaskCE obj);
    }
}
