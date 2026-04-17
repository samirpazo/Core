using Newtonsoft.Json;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {
        public DataTableAdapter TicSprint_P(DataTableRequest dt)
        {

            //return SqlHelper.SPDataTableAdapter(dt, "TicSprint_P");
            TicSprintFilter filter = dt.GetFilter<TicSprintFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicSprint_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("TspStatus", filter.TspStatus)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicSprintCE> list = ObjContext.Translate<TicSprintCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TicSprintCE> TicSprint_L(TicSprintFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TicSprint_L"
                , SqlHelper.SqlParameter("TspStatus", obj.TspStatus)
            );

            List<TicSprintCE> list = ObjContext.Translate<TicSprintCE>(reader).ToList();

            if (reader.NextResult())
            {
                var allTasks = ObjContext.Translate<TicTaskCE>(reader).ToList();

                // Procesar cada tarea: parsear ItemsDetail si contiene JSON
                foreach (var task in allTasks)
                {
                    if (!string.IsNullOrEmpty(task.ItemsDetail))
                    {
                        try
                        {
                            // ItemsDetail viene como JSON string, deserializar a lista de subtareas
                            var subtasks = JsonConvert.DeserializeObject<List<TicTaskCE>>(task.ItemsDetail);
                            task.ItemsDetail = JsonConvert.SerializeObject(subtasks ?? new List<TicTaskCE>());
                        }
                        catch
                        {
                            task.ItemsDetail = "[]";
                        }
                    }
                    else
                    {
                        task.ItemsDetail = "[]"; 
                    }
                }

                var tasksBySprintId = allTasks
                    .Where(t => t.TskID.HasValue)
                    .GroupBy(t => t.TspID)
                    .ToDictionary(g => g.Key, g => g.ToList());

                foreach (var sprint in list)
                {
                    sprint.Tasks = tasksBySprintId.ContainsKey(sprint.TspID)
                        ? tasksBySprintId[sprint.TspID]
                        : new List<TicTaskCE>();
                }
            }

            return list;
        }
        public TicSprintCE TicSprint_Activate(int TspID, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TicSprint_Activate"
                , SqlHelper.SqlParameter("TspID", TspID),
                SqlHelper.SqlParameter("UsrID", UsrID)
            );
            List<TicSprintCE> list = ObjContext.Translate<TicSprintCE>(reader).ToList();

            return list.FirstOrDefault();
        }

        public TicSprintCE TicSprint_Complete(int TspID, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TicSprint_Complete"
                , SqlHelper.SqlParameter("TspID", TspID),
                SqlHelper.SqlParameter("UsrID", UsrID)
            );

            List<TicSprintCE> list = ObjContext.Translate<TicSprintCE>(reader).ToList();

            return list.FirstOrDefault();
        }
        public TicTaskBacklogCE TicTask_AssignTask(int TskID, int TspID, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TicTask_AssignTask"
                , SqlHelper.SqlParameter("TskID", TskID)
                , SqlHelper.SqlParameter("TspID", TspID)
                , SqlHelper.SqlParameter("UsrID", UsrID)
            );

            List<TicTaskBacklogCE> list = ObjContext.Translate<TicTaskBacklogCE>(reader).ToList();

            return list.FirstOrDefault();
        }

        public TicTaskBacklogCE TicTask_RemoveTask(TicSprintTask obj, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TicTask_RemoveTask"
                , SqlHelper.SqlParameter("TskID", obj.TskID)
                , SqlHelper.SqlParameter("TspID", obj.TspID)
                , SqlHelper.SqlParameter("UsrID", UsrID)
            );

            List<TicTaskBacklogCE> list = ObjContext.Translate<TicTaskBacklogCE>(reader).ToList();

            return list.FirstOrDefault();
        }

        public List<TicTaskBacklogCE> TicTask_GetTasksBySprint(TicSprintFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TicTask_GetTasksBySprint"
                , SqlHelper.SqlParameter("TspID", obj.TspID)
            );
            List<TicTaskBacklogCE> list = ObjContext.Translate<TicTaskBacklogCE>(reader).ToList();

            // ✅ Procesar ItemsDetail: parsear JSON string a lista de subtareas
            foreach (var task in list)
            {
                if (!string.IsNullOrEmpty(task.ItemsDetail))
                {
                    try
                    {
                        var subtasks = JsonConvert.DeserializeObject<List<TicTaskBacklogCE>>(task.ItemsDetail);
                        task.Children = subtasks ?? new List<TicTaskBacklogCE>();
                        task.SubtaskCount = task.Children.Count;
                        task.SubtaskCompletedCount = task.Children.Count(c => c.TskStatus == 3);
                    }
                    catch (Exception ex)
                    {
                        task.Children = new List<TicTaskBacklogCE>();
                    }
                }
                else
                {
                    task.Children = new List<TicTaskBacklogCE>();
                }
            }
            return list;
        }

        public List<TicSprintcolumns> TicSprint_GetBoardColumns()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TicSprint_GetBoardColumns"
            );
            List<TicSprintcolumns> list = ObjContext.Translate<TicSprintcolumns>(reader).ToList();
            return list;
        }
    }
}
