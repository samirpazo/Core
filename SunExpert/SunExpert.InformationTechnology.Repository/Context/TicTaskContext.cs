using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {
        #region Paginacion
        public DataTableAdapter TicTask_P(DataTableRequest dt)
        {
            TicTaskFilter filter = dt.GetFilter<TicTaskFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicTask_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("PrsID", filter.PrsID)
                    , SqlHelper.SqlParameter("IsAdmin", filter.IsAdmin)
                    , SqlHelper.SqlParameter("TskPriority", filter.TskPriority)
                    , SqlHelper.SqlParameter("TskStatus", filter.TskStatus)
                    , SqlHelper.SqlParameter("DateBegin", filter.DateBegin)
                    , SqlHelper.SqlParameter("DateEnd", filter.DateEnd)
                    , SqlHelper.SqlParameter("AreID", filter.AreID)
                    , SqlHelper.SqlParameter("TkpID", filter.TkpID)
                    , SqlHelper.SqlParameter("TypeTask", filter.TypeTask)
                    , SqlHelper.SqlParameter("TypeClasification", filter.TypeClasification)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicTaskCE> list = ObjContext.Translate<TicTaskCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Obtener los estados de trello
        public List<TicStatusTrelloCE> TicStatusTrello_List(TicProjectCE pro)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicStatusTrello_List"
            );

            var data = ObjContext.Translate<TicStatusTrelloCE>(reader).ToList();

            foreach (var item in data)
            {
                TicTaskFilter obj = new TicTaskFilter();
                obj.StrID = item.StrID;
                obj.PrjID = pro.PrjID;
                obj.IsAdmin = pro.IsAdmin;
                obj.UsrID = pro.UsrID;
                item.child = this.TicTask_ListByStage(obj);
            }

            return data;
        }
        #endregion

        #region Listar tarea por estado
        public List<TicTaskCE> TicTask_ListByStage(TicTaskFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_ListByStage"
                , SqlHelper.SqlParameter("StrID", obj.StrID)
                , SqlHelper.SqlParameter("PrjID", obj.PrjID)
                , SqlHelper.SqlParameter("IsAdmin", obj.IsAdmin)
                , SqlHelper.SqlParameter("UsrID", obj.UsrID)
            );

            var data = ObjContext.Translate<TicTaskCE>(reader).ToList();

            return data;
        }
        #endregion

        #region Personal de TI
        public List<TicWorkerCE> TicPerson_SearchByArea(TicTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TicPerson_SearchByArea",
                    SqlHelper.SqlParameter("AreID", obj.AreID),
                    SqlHelper.SqlParameter("Search", obj.Search)
                );

            List<TicWorkerCE> list = ObjContext.Translate<TicWorkerCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Listado de Proyectos
        public List<TicTileProyectCE> TicProyect_SearchByArea(TicTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TicProyect_SerachByArea",
                    SqlHelper.SqlParameter("AreID", obj.AreID),
                    SqlHelper.SqlParameter("UsrID", obj.UsrID),
                    SqlHelper.SqlParameter("Search", obj.Search),
                    SqlHelper.SqlParameter("TkpStatus", obj.TkpStatus)
                );

            List<TicTileProyectCE> list = ObjContext.Translate<TicTileProyectCE>(reader).ToList();

            return list;
        }

        #endregion

        #region search areaname
        public List<GenAreaCE> area_SearchByAreaName(GenAreaFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "GetAreaDetailsByName",
                    SqlHelper.SqlParameter("AreName", obj.AreName)
                );

            List<GenAreaCE> list = ObjContext.Translate<GenAreaCE>(reader).ToList();

            return list;
        }

        #endregion

        #region tickets por mes
        public TicTaskCE TicTask_TicketByMonth(TicTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                  this
                  , "TicTask_TicketByMonth"
                  , SqlHelper.SqlParameter("year", obj.year)
                  , SqlHelper.SqlParameter("month", obj.month)
              );

            var data = ObjContext.Translate<TicTaskCE>(reader).FirstOrDefault();

            return data;
        }
        #endregion

        #region tickets por responsable
        public List<TicTaskCE> TicTask_ByResponsible(TicTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_ByResponsible"
                , SqlHelper.SqlParameter("year", obj.year)
                , SqlHelper.SqlParameter("month", obj.month)
            );

            var data = ObjContext.Translate<TicTaskCE>(reader).ToList();

            return data;
        }
        #endregion

        #region tickets por area
        public List<TicTaskCE> TicTask_ByArea(TicTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_ByArea"
                , SqlHelper.SqlParameter("year", obj.year)
                , SqlHelper.SqlParameter("month", obj.month)
            );

            var data = ObjContext.Translate<TicTaskCE>(reader).ToList();

            return data;
        }
        #endregion  

        #region tickets Summary
        public List<TicTaskCE> TicTaskSummary(TicTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTaskSummary"
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            var data = ObjContext.Translate<TicTaskCE>(reader).ToList();

            return data;
        }
        #endregion 
        #region tickets de los ultimos 6 meses
        public List<TicTaskCE> TicTask_LastMonth(TicTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_LastMonth"
            );

            var data = ObjContext.Translate<TicTaskCE>(reader).ToList();

            return data;
        }
        #endregion


        #region ticketsTarget por proy
        public List<TictaskProyectTarget> TicTaskTarget_byProyect(TictaskProyectTarget obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TictaskProyectTarget_L"
                , SqlHelper.SqlParameter("TkpID", obj.TkpID)
            );

            var data = ObjContext.Translate<TictaskProyectTarget>(reader).ToList();

            return data;
        }
        #endregion
        public List<TicTaskCondition> TicCondition_byTask(TicTaskCondition obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTaskCondition_L"
                , SqlHelper.SqlParameter("TskID", obj.TskID)
            );

            var data = ObjContext.Translate<TicTaskCondition>(reader).ToList();

            return data;
        }

        public List<TicTaskCE> TicTask_byTskStatus(TicTaskCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_ByTskStatus"
                , SqlHelper.SqlParameter("TskStatus", obj.TskStatus)
                , SqlHelper.SqlParameter("UsrID", obj.UsrID)
            );

            var data = ObjContext.Translate<TicTaskCE>(reader).ToList();

            return data;
        }

        public List<TicTaskConditionCE> TicTaskCondition_Task(TicTaskConditionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTaskCondition_U"
                , SqlHelper.SqlParameter("TskID", obj.TskID)
                , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("TkcIDT", obj.TkcIDT)
                , SqlHelper.SqlParameter("TkcIDF", obj.TkcIDF)
            );

            var data = ObjContext.Translate<TicTaskConditionCE>(reader).ToList();

            return data;
        }
        public List<TicTaskUnloadExcelCE> TicTaskGeneralSummary(TicTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTaskGeneralSummary"
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            var data = ObjContext.Translate<TicTaskUnloadExcelCE>(reader).ToList();

            return data;
        }

        public List<TicTaskCE> TicTaskHistory_L(TicTaskCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTaskHistory_L"
                , SqlHelper.SqlParameter("TskID", obj.TskID)
            );

            var data = ObjContext.Translate<TicTaskCE>(reader).ToList();

            return data;
        }
        public TicTaskCE TicTask_Transfer(TicTaskCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_Transfer"
                , SqlHelper.SqlParameter("TskID", obj.TskID)
                , SqlHelper.SqlParameter("TkpID", obj.TkpID)
                , SqlHelper.SqlParameter("TskReasonTraslate", obj.TskReasonTraslate)
                , SqlHelper.SqlParameter("PrsIDTraslate", obj.PrsIDTraslate)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
            );

            var data = ObjContext.Translate<TicTaskCE>(reader).FirstOrDefault();

            return data;
        }

        public List<TicTaskCE> TicTask_SubTasksByParent(TicTaskCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_SubTasksByParent"
                , SqlHelper.SqlParameter("TskParentID", obj.TskParentID)
            );
            var data = ObjContext.Translate<TicTaskCE>(reader).ToList();
            return data;
        }
    }
}
