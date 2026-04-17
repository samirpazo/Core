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
        public DataTableAdapter TicEquipmentAssignamentNew_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<TicEquipmentAssignamentNewFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentAssignamentNew_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("EanDateFrom", filter.EanDateFrom)
                , SqlHelper.SqlParameter("EanDateUntil", filter.EanDateUntil)
                , SqlHelper.SqlParameter("AreID", filter.AreID)
                , SqlHelper.SqlParameter("CgeTypeAssigns", filter.CgeTypeAssigns)
                , SqlHelper.SqlParameter("EanZone", filter.EanZone)
                , SqlHelper.SqlParameter("EanStatus", filter.EanStatus)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicEquipmentAssignamentNewCE> list = ObjContext.Translate<TicEquipmentAssignamentNewCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Listar y buscar
        public TicEquipmentAssignamentNewCE TicEquipmentAssignamentNew_L(int EanID, int Devolution)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "TicEquipmentAssignamentNew_L",
                SqlHelper.SqlParameter("EanID", EanID),
                SqlHelper.SqlParameter("Devolution", Devolution)
            );

            TicEquipmentAssignamentNewCE r = ObjContext.Translate<TicEquipmentAssignamentNewCE>(reader).FirstOrDefault()
                                              ?? new TicEquipmentAssignamentNewCE();

            reader.NextResult();
            if (r != null)
            {
                r.ItemsDetail = ObjContext.Translate<TicEquipmentAssignamentNewDetailCE>(reader).ToList()
                                ?? new List<TicEquipmentAssignamentNewDetailCE>();
            }

            reader.NextResult();
            var characteristics = ObjContext.Translate<TicEquipmentCharacteristicCE>(reader).ToList()
                                  ?? new List<TicEquipmentCharacteristicCE>();

            if (r.ItemsDetail != null && r.ItemsDetail.Count > 0)
            {
                foreach (var detail in r.ItemsDetail)
                {
                    detail.ItemsCharacteristics = characteristics
                        .Where(c => c.CgeID == detail.CgeID)
                        .ToList() ?? new List<TicEquipmentCharacteristicCE>();
                }
            }

            reader.NextResult();
            var accessorys = ObjContext.Translate<TicEquipmentAccessoryCE>(reader).ToList()
                                  ?? new List<TicEquipmentAccessoryCE>();

            if (r.ItemsDetail != null && r.ItemsDetail.Count > 0)
            {
                foreach (var detail in r.ItemsDetail)
                {
                    detail.ItemsAccessory = accessorys
                        .Where(c => c.CgeID == detail.CgeID)
                        .ToList() ?? new List<TicEquipmentAccessoryCE>();
                }
            }

            return r;
        }

        public List<TicEquipmentDetailDevolutionCE> TicEquipmentAssignamentNew_LD(int EanID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicEquipment_LD"
                    , SqlHelper.SqlParameter("EanID", EanID)
                );

            List<TicEquipmentDetailDevolutionCE> list = ObjContext.Translate<TicEquipmentDetailDevolutionCE>(reader).ToList();

            return list;
        }
        #endregion


        #region Excel
        public DataTable TicEquipmentAssignamentNew_Excel(DataTableRequest dt)
        {
            var filter = dt.GetFilter<TicEquipmentAssignamentNewFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentAssignamentNew_E"
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("EanDateFrom", filter.EanDateFrom)
                , SqlHelper.SqlParameter("EanDateUntil", filter.EanDateUntil)
                , SqlHelper.SqlParameter("AreID", filter.AreID)
                , SqlHelper.SqlParameter("CgeTypeAssigns", filter.CgeTypeAssigns)
                , SqlHelper.SqlParameter("EanZone", filter.EanZone)
                , SqlHelper.SqlParameter("EanStatus", filter.EanStatus)
                );

            DataTable rta = new DataTable();
            rta.Load(reader);
            return rta;
        }

        #endregion


        #region ListarAsignacionesConUsuariosAsignados
        public List<TicEquipmentAssignamentNewCE> TicAssignamentWithUsersExpired_L(TicEquipmentAssignamentNewFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentAssignamentNew_P"
                , SqlHelper.SqlParameter("Length", "-1")
                //, SqlHelper.SqlParameter("Start", dt.start)
                //, SqlHelper.SqlParameter("Column", dt.orderColumn)
                //, SqlHelper.SqlParameter("Dir", dt.orderDir)
                //, SqlHelper.SqlParameter("Search", filter.Search)
                //, SqlHelper.SqlParameter("EanDateFrom", filter.EanDateFrom)
                //, SqlHelper.SqlParameter("EanDateUntil", filter.EanDateUntil)
                //, SqlHelper.SqlParameter("AreID", filter.AreID)
                //, SqlHelper.SqlParameter("CgeTypeAssigns", filter.CgeTypeAssigns)
                //, SqlHelper.SqlParameter("EanZone", filter.EanZone)
                , SqlHelper.SqlParameter("EanStatus", filter.EanStatus)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();
            //List<TicEquipmentAssignamentNewCE> pagination = ObjContext.Translate<TicEquipmentAssignamentNewCE>(reader).ToList();

            reader.NextResult();
            List<TicEquipmentAssignamentNewCE> list = ObjContext.Translate<TicEquipmentAssignamentNewCE>(reader).ToList();

            return list;
        }
        #endregion

    }
}
