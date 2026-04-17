using Newtonsoft.Json;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {
        public DataTableAdapter TicEquipmentMaintenanceTasks_P(DataTableRequest dt)
        {
            TicEquipmentMaintenanceTasksFilter filter = dt.GetFilter<TicEquipmentMaintenanceTasksFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipmentMaintenanceTasks_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("DateStart", filter.DateStart)
                    , SqlHelper.SqlParameter("DateEnd", filter.DateEnd)
                    , SqlHelper.SqlParameter("StatusMaintenance", filter.StatusMaintenance)
                    , SqlHelper.SqlParameter("UsrID", filter.UsrID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicEquipmentMaintenanceTasksCE> list = ObjContext.Translate<TicEquipmentMaintenanceTasksCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public bool TicEquipmentMaintenanceTasks_UpdateStatus(TicEquipmentMaintenanceChangeStatus obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "TicEquipmentMaintenanceTasks_UpdateStatus",
                SqlHelper.SqlParameter("EmdID", obj.EmdID)
                , SqlHelper.SqlParameter("NewStatus", obj.NewStatus)
                , SqlHelper.SqlParameter("UsrID", obj.UsrID)

            );
            return true;
        }
        public TicEquipmentMaintenanceReportByIdCE TicEquipmentMaintenance_GetReportByID(int EmdID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "TicEquipmentMaintenance_GetReportByID",
                SqlHelper.SqlParameter("EmdID", EmdID)
            );

            var report = ObjContext.Translate<TicEquipmentMaintenanceReportByIdCE>(reader).FirstOrDefault();

            if (report == null)
                return null;

            if (reader.NextResult())
                report.TicEquipmentMaintenanceReportRAMs = ObjContext.Translate<TicEquipmentMaintenanceReportRAMByIdCE>(reader).ToList();

            if (reader.NextResult())
                report.TicEquipmentMaintenanceReportStorages = ObjContext.Translate<TicEquipmentMaintenanceReportStorageByIdCE>(reader).ToList();

            return report;
        }
        public List<TicEquipmentMaintenanceReprogramByIdCE> TicEquipmentMaintenance_GetReprogramByID(int EmdID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipmentMaintenanceDetailReprogram_L"
                    , SqlHelper.SqlParameter("EmdID", EmdID)
                );

            List<TicEquipmentMaintenanceReprogramByIdCE> list = ObjContext.Translate<TicEquipmentMaintenanceReprogramByIdCE>(reader).ToList();

            return list;
        }

        public TicEquipmentMaintenanceDetailReportCE TicEquipmentMaintenanceDetail_Report(int EmdID)
        {
            // Ejecutamos el SP usando tu DataReader
            using (var reader = SqlHelper.ExecuteDataReader(
                this,
                "TicEquipmentMaintenanceDetail_Report",
                SqlHelper.SqlParameter("EmdID ", EmdID)
                ))
            {
                // Leemos el JSON que devuelve el SP
                string jsonResult = string.Empty;
                if (reader.Read())
                {
                    // Suponiendo que el JSON viene en la primera columna
                    jsonResult = reader[0]?.ToString();
                }

                if (string.IsNullOrEmpty(jsonResult))
                    return new TicEquipmentMaintenanceDetailReportCE();

                // Deserializamos el JSON a nuestra lista de objetos
                TicEquipmentMaintenanceDetailReportCE list = JsonConvert.DeserializeObject<TicEquipmentMaintenanceDetailReportCE>(jsonResult);
                return list ?? new TicEquipmentMaintenanceDetailReportCE();

            }
        }







    }
}
