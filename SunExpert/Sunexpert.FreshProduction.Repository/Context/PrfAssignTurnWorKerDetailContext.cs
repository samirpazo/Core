using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfTurnDetail_P(DataTableRequest dt)
        {
            PrfAssignTurnWorKerDetailCE usr = dt.GetFilter<PrfAssignTurnWorKerDetailCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAssignTurnWorkerDetail_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("TrnID", usr.TrnID)
                 , SqlHelper.SqlParameter("AtaID", usr.AtaID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfAssignTurnWorKerDetailCE> list = ObjContext.Translate<PrfAssignTurnWorKerDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public DataTableAdapter PrfTurnDetail_P2(DataTableRequest dt)
        {
            PrfAssignTurnWorKerDetailCE usr = dt.GetFilter<PrfAssignTurnWorKerDetailCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAssignTurnWorkerDetail_P2"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("TrnID", usr.TrnID)
                 , SqlHelper.SqlParameter("AtaID", usr.AtaID)
                 , SqlHelper.SqlParameter("AreID", usr.AreID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfAssignTurnWorKerDetailCE> list = ObjContext.Translate<PrfAssignTurnWorKerDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<GenParameterQRCE> qr_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "GenParameterQR_List"
                );
            List<GenParameterQRCE> list = ObjContext.Translate<GenParameterQRCE>(reader).ToList();
            return list;
        }


    }
}


