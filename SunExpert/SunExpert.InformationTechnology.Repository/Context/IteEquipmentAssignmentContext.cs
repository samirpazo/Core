using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Verificar si tiene permiso para equipo
        public IteEquipmentAssignmentCE IteEquipmentAssignment_EquipmentVerification(IteEquipmentAssignmentCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "IteEquipmentAssignment_EquipmentVerification"
                    , SqlHelper.SqlParameter("TeaID", obj.TeaID)
                );

            return ObjContext.Translate<IteEquipmentAssignmentCE>(reader).FirstOrDefault();
        }
        #endregion

        #region Paginación
        public DataTableAdapter IteEquipmentAssignment_P(DataTableRequest dt)
        {
            IteEquipmentAssignmentCE filter = dt.GetFilter<IteEquipmentAssignmentCE>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "IteEquipmentAssignment_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("QrStatus", filter.QrStatus)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<IteEquipmentAssignmentCE> list = ObjContext.Translate<IteEquipmentAssignmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region MyRegion
        public void IteEquipmentAssignment_AssignQr(int teaID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "IteEquipmentAssignment_AssignQr"
                    , SqlHelper.SqlParameter("teaID", teaID)
                );
        }
        #endregion
    }
}
