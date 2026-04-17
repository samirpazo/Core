using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasAgriculturalFarmResponsibleSupervisorByPagination(DataTableRequest dt)
        {
            TasAgriculturalFarmResponsibleSupervisorCE usr = dt.GetFilter<TasAgriculturalFarmResponsibleSupervisorCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAgriculturalFarmResponsibleSupervisorCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("FagID", usr.FagID)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasAgriculturalFarmResponsibleSupervisorCE> list = ObjContext.Translate<TasAgriculturalFarmResponsibleSupervisorCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TasAgriculturalFarmCE> TasSupervisor_ListWithFarms(int? ZonID = null,byte? sizeType = null, byte? typePartner = null)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasSupervisor_ListWithFarms"
                , SqlHelper.SqlParameter("ZonID", ZonID)
                , SqlHelper.SqlParameter("SizeType", sizeType)
                , SqlHelper.SqlParameter("TypePartner", typePartner)
                );

            var rt = ObjContext.Translate<TasAgriculturalFarmCE>(reader).ToList();
            return rt;
        }

    }
}
