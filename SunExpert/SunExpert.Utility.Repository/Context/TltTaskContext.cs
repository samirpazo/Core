using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityContext
    {
        #region Paginacion
        public DataTableAdapter TltTask_P(DataTableRequest dt)
        {
            TltTaskFilter filter = dt.GetFilter<TltTaskFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TltTask_P"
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

            List<TltTaskCE> list = ObjContext.Translate<TltTaskCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Obtener los estados de trello
        public List<TltStatusTrelloCE> TltStatusTrello_List(TltProjectCE pro)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicStatusTrello_List"
            );

            var data = ObjContext.Translate<TltStatusTrelloCE>(reader).ToList();

            foreach (var item in data)
            {
                TltTaskFilter obj = new TltTaskFilter();
                obj.StrID = item.StrID;
                obj.PrjID = pro.PrjID;
                obj.IsAdmin = pro.IsAdmin;
                obj.UsrID = pro.UsrID;
                item.child = this.TltTask_ListByStage(obj);
            }

            return data;
        }
        #endregion

        #region Listar tarea por estado
        public List<TltTaskCE> TltTask_ListByStage(TltTaskFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_ListByStage"
                , SqlHelper.SqlParameter("StrID", obj.StrID)
                , SqlHelper.SqlParameter("PrjID", obj.PrjID)
                , SqlHelper.SqlParameter("IsAdmin", obj.IsAdmin)
                , SqlHelper.SqlParameter("UsrID", obj.UsrID)
            );

            var data = ObjContext.Translate<TltTaskCE>(reader).ToList();

            return data;
        }
        #endregion

        #region Personal de TI
        public List<TltWorkerCE> TltPerson_SearchByArea(TltTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TltPerson_SearchByArea",
                    SqlHelper.SqlParameter("AreID", obj.AreID),
                    SqlHelper.SqlParameter("Search", obj.Search)
                );

            List<TltWorkerCE> list = ObjContext.Translate<TltWorkerCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Listado de Proyectos
        public List<TltTileProyectCE> TltProyect_SearchByArea(TltTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TltProyect_SerachByArea",
                    SqlHelper.SqlParameter("AreID", obj.AreID),
                    SqlHelper.SqlParameter("UsrID", obj.UsrID),
                    SqlHelper.SqlParameter("Search", obj.Search),
                    SqlHelper.SqlParameter("TkpStatus", obj.TkpStatus)
                );

            List<TltTileProyectCE> list = ObjContext.Translate<TltTileProyectCE>(reader).ToList();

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
        public TltTaskCE TltTask_TicketByMonth(TltTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                  this
                  , "TicTask_TicketByMonth"
                  , SqlHelper.SqlParameter("year", obj.year)
                  , SqlHelper.SqlParameter("month", obj.month)
              );

            var data = ObjContext.Translate<TltTaskCE>(reader).FirstOrDefault();

            return data;
        }
        #endregion

        #region tickets por responsable
        public List<TltTaskCE> TltTask_ByResponsible(TltTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_ByResponsible"
                , SqlHelper.SqlParameter("year", obj.year)
                , SqlHelper.SqlParameter("month", obj.month)
            );

            var data = ObjContext.Translate<TltTaskCE>(reader).ToList();

            return data;
        }
        #endregion

        #region tickets por area
        public List<TltTaskCE> TltTask_ByArea(TltTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_ByArea"
                , SqlHelper.SqlParameter("year", obj.year)
                , SqlHelper.SqlParameter("month", obj.month)
            );

            var data = ObjContext.Translate<TltTaskCE>(reader).ToList();

            return data;
        }
        #endregion  

        #region tickets Summary
        public List<TltTaskCE> TltTaskSummary(TltTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TltTaskSummary"
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            var data = ObjContext.Translate<TltTaskCE>(reader).ToList();

            return data;
        }
        #endregion 
        #region tickets de los ultimos 6 meses
        public List<TltTaskCE> TltTask_LastMonth(TltTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicTask_LastMonth"
            );

            var data = ObjContext.Translate<TltTaskCE>(reader).ToList();

            return data;
        }
        #endregion


        #region ticketsTarget por proy
        public List<TltTaskProyectTarget> TltTaskTarget_byProyect(TltTaskProyectTarget obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TltTaskProyectTarget_L"
                , SqlHelper.SqlParameter("TkpID", obj.TkpID)
            );

            var data = ObjContext.Translate<TltTaskProyectTarget>(reader).ToList();

            return data;
        }
        #endregion
        public List<TltTaskCondition> TltCondition_byTask(TltTaskCondition obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TltTaskCondition_L"
                , SqlHelper.SqlParameter("TskID", obj.TskID)
            );

            var data = ObjContext.Translate<TltTaskCondition>(reader).ToList();

            return data;
        }

        public List<TltTaskCE> TltTask_byTskStatus(TltTaskCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TltTask_L"
                , SqlHelper.SqlParameter("TskStatus", obj.TskStatus)
                , SqlHelper.SqlParameter("UsrID", obj.UsrID)
            );

            var data = ObjContext.Translate<TltTaskCE>(reader).ToList();

            return data;
        }

        public List<TltTaskConditionCE> TltTaskCondition_Task(TltTaskConditionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TltTaskCondition_U"
                , SqlHelper.SqlParameter("TskID", obj.TskID)
                , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("TkcIDT", obj.TkcIDT)
                , SqlHelper.SqlParameter("TkcIDF", obj.TkcIDF)
            );

            var data = ObjContext.Translate<TltTaskConditionCE>(reader).ToList();

            return data;
        }
        public List<TltTaskUnloadExcelCE> TltTaskGeneralSummary(TltTaskFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TltTaskGeneralSummary"
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            var data = ObjContext.Translate<TltTaskUnloadExcelCE>(reader).ToList();

            return data;
        }

        public List<TltTaskCE> TltTaskHistory_L(TltTaskCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TltTaskHistory_L"
                , SqlHelper.SqlParameter("TskID", obj.TskID)
            );

            var data = ObjContext.Translate<TltTaskCE>(reader).ToList();

            return data;
        }

        public TltTaskCE TltTask_Transfer(TltTaskCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TltTask_Transfer"
                , SqlHelper.SqlParameter("TskID", obj.TskID)
                , SqlHelper.SqlParameter("TkpID", obj.TkpID)
                , SqlHelper.SqlParameter("TskReasonTraslate", obj.TskReasonTraslate)
                , SqlHelper.SqlParameter("PrsIDTraslate", obj.PrsIDTraslate)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
            );

            var data = ObjContext.Translate<TltTaskCE>(reader).FirstOrDefault();

            return data;
        }
    }
}
