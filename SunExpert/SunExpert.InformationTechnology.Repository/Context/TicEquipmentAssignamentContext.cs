using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentAssignament_P(DataTableRequest dt)
        {
            var fl = dt.GetFilter<TicEquipmentAssignamentCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentAssignament_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AreID", fl.AreID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicEquipmentAssignamentCE> list = ObjContext.Translate<TicEquipmentAssignamentCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;

        }
        #endregion

        #region buscar por trabajador
        public TicEquipmentAssignamentCE TicEquipmentAssignament_Search(TicEquipmentAssignamentFilter dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentAssignament_Search"
                , SqlHelper.SqlParameter("AsgID", dt.AsgID)
                , SqlHelper.SqlParameter("NtpDocumentNumber", dt.NtpDocumentNumber)
                , SqlHelper.SqlParameter("NtpID", dt.NtpID)
            );

            TicEquipmentAssignamentCE dto;
            dto = ObjContext.Translate<TicEquipmentAssignamentCE>(reader).FirstOrDefault();

            if (dto != null)
            {
                reader.NextResult();
                dto.TicEquipmentAssignamentDetails = ObjContext.Translate<TicEquipmentAssignamentDetailCE>(reader).ToList();
            }


            return dto;
        }

        #endregion


        #region Para reporte de cargo
        public DataTable TicEquipmentAsisgnament_DeliveryCharge(TicEquipmentAssignamentFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "TicEquipmentAssignament_DeliveryCharge",
                    SqlHelper.SqlParameter("NtpID", fil.NtpID)
                );

            DataTable rt = new DataTable();
            rt.Load(reader);

            return rt;
        }
        #endregion

        #region Para detalle de reporte de cargo
        public List<TicEquipmentAssignamentDetailCE> TicEquipmentAsisgnamentDetail_DeliveryCharge(TicEquipmentAssignamentDetailFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "TicEquipmentAsisgnamentDetail_DeliveryCharge",
                   SqlHelper.SqlParameter("AsgID", fil.AsgID)
               );

            List<TicEquipmentAssignamentDetailCE> dto = ObjContext.Translate<TicEquipmentAssignamentDetailCE>(reader).ToList();

            return dto;
        }
        #endregion

    }
}
