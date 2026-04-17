using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Listar y buscar detalles
        public List<TicEquipmentAssignamentDetailCE> TicEquipmentAssignamentDetail_L(TicEquipmentAssignamentDetailFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentAssignamentDetail_L"
                , SqlHelper.SqlParameter("AsgID", fil.AsgID)
                , SqlHelper.SqlParameter("NtpID", fil.NtpID)
                , SqlHelper.SqlParameter("CptID", fil.CptID)
                , SqlHelper.SqlParameter("Search", fil.Search)
                );

            List<TicEquipmentAssignamentDetailCE> list = ObjContext.Translate<TicEquipmentAssignamentDetailCE>(reader).ToList();

            return list;
        }
        #endregion

    }
}
