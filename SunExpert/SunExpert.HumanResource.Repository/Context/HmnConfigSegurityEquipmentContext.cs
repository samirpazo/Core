using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnConfigSegurityEquipment> HmnConfigSegurityEquipment_L(HmnConfigSegurityEquipment obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                 this
                 , "HmnConfigSegurityEquipment_L"
                 , SqlHelper.SqlParameter("ArtCode", obj.ArtCode)
                 , SqlHelper.SqlParameter("PstID", obj.PstID)
             );

            var data = ObjContext.Translate<HmnConfigSegurityEquipment>(reader).ToList();

            return data;
        }

        public DataTableAdapter HmnConfigSegurityEquipment_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnConfigSegurityEquipment>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnConfigSegurityEquipment_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("PstID", filter.PstID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnConfigSegurityEquipmentCE> list = ObjContext.Translate<HmnConfigSegurityEquipmentCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }

    }
}
