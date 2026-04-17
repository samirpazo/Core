using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasParamTypeMaterial_P(DataTableRequest dt)
        {
            TasParamTypeMaterialFilter flt = dt.GetFilter<TasParamTypeMaterialFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasParamTypeMaterials_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", flt.Search)
                    );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasParamTypeMaterialCE> list = ObjContext.Translate<TasParamTypeMaterialCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TasParamTypeMaterialCE> TasParamTypeMaterial_L(TasParamTypeMaterialFilter fl)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasParamTypeMaterials_L"
                , SqlHelper.SqlParameter("Search", fl.Search)
            );

            List<TasParamTypeMaterialCE> list = ObjContext.Translate<TasParamTypeMaterialCE>(reader).ToList();

            return list;
        }

    }
}
