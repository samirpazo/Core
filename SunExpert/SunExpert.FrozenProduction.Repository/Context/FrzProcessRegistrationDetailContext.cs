using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzProcessRegistrationDetail_P(DataTableRequest dt)
        {
            FrzProcessRegistrationDetailCE usr = dt.GetFilter<FrzProcessRegistrationDetailCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzProcessRegistrationDetail_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzProcessRegistrationDetailCE> list = ObjContext.Translate<FrzProcessRegistrationDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        #region Obtener todos los detalles de un pallet abastecido
        public List<FrzProcessRegistrationDetailCE> FrzProcessRegistrationDetail_Search(FrzProcessRegistrationDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzProcessRegistrationDetail_Search",
                    SqlHelper.SqlParameter("FprID", obj.FprID)
                );

            return ObjContext.Translate<FrzProcessRegistrationDetailCE>(reader).ToList();
        }
        #endregion


    }
}
