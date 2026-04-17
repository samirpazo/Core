using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasHarvestMaterialByPagination(DataTableRequest dt)
        {
            TasHarvestMaterialCE usr = dt.GetFilter<TasHarvestMaterialCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasHarvestMaterialCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DedID", usr.DedID)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasHarvestMaterialCE> list = ObjContext.Translate<TasHarvestMaterialCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<TasHarvestMaterialCE> HarvestMaterial_List(int DedValue)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(this, "TasHarvestMaterial_List",
                        SqlHelper.SqlParameter("@Cultive", DedValue));
                List<TasHarvestMaterialCE> list = ObjContext.Translate<TasHarvestMaterialCE>(reader).ToList();
                return list;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }
    }
}
