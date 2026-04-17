using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        #region MngFuelVoucher
        public MngFuelVoucherCE MngFuelVoucherCERecord(MngFuelVoucherCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngFuelVoucherCE_S"
                , SqlHelper.SqlParameter("FlvID", obj.FlvID)
            );

            return ObjContext.Translate<MngFuelVoucherCE>(reader).FirstOrDefault();
        }
        public DataTableAdapter MngFuelVoucherCEPagination(DataTableRequest dt)
        {
            MngFuelVoucherCE obj = dt.GetFilter<MngFuelVoucherCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "MngFuelVoucherCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                      , SqlHelper.SqlParameter("FlvDateInit", obj.FlvDate)
                            , SqlHelper.SqlParameter("FlvDateEnd", obj.FlvDateEnd)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngFuelVoucherCE> list = ObjContext.Translate<MngFuelVoucherCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        #endregion

    }
}
