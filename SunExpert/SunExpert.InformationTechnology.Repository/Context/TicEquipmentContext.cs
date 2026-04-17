using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Paginacion
        public DataTableAdapter TicEquipment_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<TicEquipmentFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipment_P"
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
                , SqlHelper.SqlParameter("CgeID", filter.CgeID)

                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicEquipmentCE> list = ObjContext.Translate<TicEquipmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Listar y buscar
        public List<TicEquipmentCE> TicEquipment_L(TicEquipmentListFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipment_L"
                    , SqlHelper.SqlParameter("CgeTypeAssigns", obj.CgeTypeAssigns)
                    , SqlHelper.SqlParameter("Search", obj.Search)
                );

            List<TicEquipmentCE> list = ObjContext.Translate<TicEquipmentCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Historial Asignaciones Equipo
        public List<TicEquipmentHistoryCE> TicEquipment_H(int CgeID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipment_H"
                    , SqlHelper.SqlParameter("CgeID", CgeID)
                //, SqlHelper.SqlParameter("Search", obj.Search)
                );

            List<TicEquipmentHistoryCE> list = ObjContext.Translate<TicEquipmentHistoryCE>(reader).ToList();

            return list;
        }
        #endregion


        #region Estaditicas Gráficas
        public TicDashboardStatistics statistics()
        {

            var result = new TicDashboardStatistics();

            var reader = SqlHelper.ExecuteDataReader(
                    this, "TicEquipment_STAT"
                );

            var totals = ObjContext.Translate<TicDashboardStatistics>(reader).FirstOrDefault();
            result.TotalEquipment = totals.TotalEquipment;
            result.TotalAccessories = totals.TotalAccessories;

            reader.NextResult();
            result.GroupTenencyEquipments = ObjContext.Translate<TicDashboardTableStatisticsCE>(reader).ToList();

            reader.NextResult();
            result.GroupCategoryEquipments = ObjContext.Translate<TicDashboardTableStatisticsCE>(reader).ToList();

            reader.NextResult();
            result.GroupStatusLicences = ObjContext.Translate<TicDashboardTableStatisticsCE>(reader).ToList();

            reader.NextResult();
            result.GroupStatusEquipments = ObjContext.Translate<TicDashboardTableStatisticsCE>(reader).ToList();

            reader.NextResult();
            result.GroupAssignsAreaEquipments = ObjContext.Translate<TicDashboardTableStatisticsCE>(reader).ToList();

            reader.NextResult();
            result.GroupMonthEquipments = ObjContext.Translate<TicDashboardTableStatisticsCE>(reader).ToList();

            return result;
        }
        #endregion

        #region Lista Solo por Serie
        public List<TicEquipmentCE> TicEquipment_BySerie(TicEquipmentListFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipment_BySerie"
                    , SqlHelper.SqlParameter("Search", obj.Search)
                );

            List<TicEquipmentCE> list = ObjContext.Translate<TicEquipmentCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Reporte Excel
        public DataTable TicEquipment_Excel(TicEquipmentFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "TicEquipment_R"
               , SqlHelper.SqlParameter("CgeDateFrom", filter.CgeDateFrom)
               , SqlHelper.SqlParameter("CgeDateUntil", filter.CgeDateUntil)
               , SqlHelper.SqlParameter("CgeTypeAssigns", filter.CgeTypeAssigns)
               , SqlHelper.SqlParameter("AreID", filter.AreID)
               , SqlHelper.SqlParameter("EanZone", filter.EanZone)
               , SqlHelper.SqlParameter("CgeStatus", filter.CgeStatus)
               , SqlHelper.SqlParameter("CgeTypeTenure", filter.CgeTypeTenure)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion


        #region Detalle Alquiler
        public TicEquipmentRentalCE TicEquipmentRental_Detail(TicEquipmentAccessoryFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "EquipmentRentals_GetByCgeId"
               , SqlHelper.SqlParameter("CgeID", flt.CgeID)
           );

            TicEquipmentRentalCE rentail = ObjContext.Translate<TicEquipmentRentalCE>(reader).FirstOrDefault();

            return rentail;
        }
        #endregion
    }
}
