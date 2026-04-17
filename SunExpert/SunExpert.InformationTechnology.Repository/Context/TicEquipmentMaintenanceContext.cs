using Newtonsoft.Json;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {
        public DataTableAdapter TicEquipmentMaintenance_P(DataTableRequest dt)
        {
            TicEquipmentMaintenanceFilter filter = dt.GetFilter<TicEquipmentMaintenanceFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipmentMaintenance_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("DateStart", filter.DateStart)
                    , SqlHelper.SqlParameter("DateEnd", filter.DateEnd)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicEquipmentMaintenanceCE> list = ObjContext.Translate<TicEquipmentMaintenanceCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public DataTableAdapter TicEquipmentMaintenanceDetail_P(DataTableRequest dt)
        {
            TicEquipmentFilter filter = dt.GetFilter<TicEquipmentFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipmentMaintenanceDetail_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("CgeDateFrom", filter.CgeDateFrom)
                    , SqlHelper.SqlParameter("CgeDateUntil", filter.CgeDateUntil)
                    , SqlHelper.SqlParameter("CgeTypeAssigns", filter.CgeTypeAssigns)
                    , SqlHelper.SqlParameter("AreID", filter.AreID)
                    , SqlHelper.SqlParameter("EanZone", filter.EanZone)
                    , SqlHelper.SqlParameter("CgeStatus", filter.CgeStatus)
                    , SqlHelper.SqlParameter("CgeTypeTenure", filter.CgeTypeTenure)
                    , SqlHelper.SqlParameter("CgeTypeEquipment", filter.CgeTypeEquipment)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicEquipmentCE> list = ObjContext.Translate<TicEquipmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }






        public List<TicEquipmentMaintenanceListCE> TicEquipmentMaintenance_L(TicEquipmentMaintenanceListFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipmentMaintenance_L"
                    , SqlHelper.SqlParameter("FullNameSoport", obj.FullNameSoport)
                );

            List<TicEquipmentMaintenanceListCE> list = ObjContext.Translate<TicEquipmentMaintenanceListCE>(reader).ToList();

            return list;
        }
        public List<TicEquipmentMaintenanceByIdCE> TicEquipmentMaintenance_GetMaintenanceByID(int TemID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipmentMaintenance_SearchByID"
                    , SqlHelper.SqlParameter("TemID", TemID)
                );

            List<TicEquipmentMaintenanceByIdCE> list = ObjContext.Translate<TicEquipmentMaintenanceByIdCE>(reader).ToList();

            return list;
        }
        public bool TicEquipmentMaintenance_D(int TemID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "TicEquipmentMaintenance_D", 
                SqlHelper.SqlParameter("TemID", TemID)
            );
            return true;
        }


        public List<TicEquipmentMaintenanceGroupDetailCE> TicEquipmentMaintenanceGroup_Detail(int EmgID)
        {
            // Ejecutamos el SP usando tu DataReader
            using (var reader = SqlHelper.ExecuteDataReader(
                this,
                "TicEquipmentMaintenanceGroup_Detail",
                SqlHelper.SqlParameter("EmgID", EmgID)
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
                    return new List<TicEquipmentMaintenanceGroupDetailCE>();

                // Deserializamos el JSON a nuestra lista de objetos
                List<TicEquipmentMaintenanceGroupDetailCE> list = JsonConvert.DeserializeObject<List<TicEquipmentMaintenanceGroupDetailCE>>(jsonResult);
                return list ?? new List<TicEquipmentMaintenanceGroupDetailCE>();

            }
        }


        public List<TicEquipmentMaintenanceDetailReprograListCE> TicEquipmentMaintenanceDetailReprogram_List(int EmgID)
        {
            // Ejecutamos el SP usando tu DataReader
            using (var reader = SqlHelper.ExecuteDataReader(
                this,
                "TicEquipmentMaintenanceDetailReprogram_List",
                SqlHelper.SqlParameter("EmgID", EmgID)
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
                    return new List<TicEquipmentMaintenanceDetailReprograListCE>();

                // Deserializamos el JSON a nuestra lista de objetos
                List<TicEquipmentMaintenanceDetailReprograListCE> list = JsonConvert.DeserializeObject<List<TicEquipmentMaintenanceDetailReprograListCE>>(jsonResult);
                return list ?? new List<TicEquipmentMaintenanceDetailReprograListCE>();

            }
        }




    }
}
