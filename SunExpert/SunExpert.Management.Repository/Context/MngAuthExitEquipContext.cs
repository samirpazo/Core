using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        public DataTableAdapter MngAuthExitEquip_P(DataTableRequest dt)
        {
            MngAuthorizedExitEquipmentCE obj = dt.GetFilter<MngAuthorizedExitEquipmentCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "MngAuthorizedExitEquipment_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("PstID", obj.PstID)
                , SqlHelper.SqlParameter("TypeEquipment", obj.TypeEquipment)
                , SqlHelper.SqlParameter("MngBeginDate", obj.MngBeginDate)
            // , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngAuthorizedExitEquipmentCE> list = ObjContext.Translate<MngAuthorizedExitEquipmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        public List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_List(MngAuthorizedExitEquipmentCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "MngAuthorizedExitEquipment_L",
                    SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );

            List<MngAuthorizedExitEquipmentCE> list = ObjContext.Translate<MngAuthorizedExitEquipmentCE>(reader).ToList();

            return list;
        }
        public List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_ListPDF(MngAuthorizedExitEquipmentCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "MngAuthorizedEquipmentExitByWeek",
                    SqlHelper.SqlParameter("MngBeginDate", obj.MngBeginDate),
                    SqlHelper.SqlParameter("MngEndDate", obj.MngEndDate)
                );

            List<MngAuthorizedExitEquipmentCE> list = ObjContext.Translate<MngAuthorizedExitEquipmentCE>(reader).ToList();

            return list;
        }

    }
}
