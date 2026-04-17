using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzProcessRegistration_P(DataTableRequest dt)
        {
            FrzProcessRegistrationCE usr = dt.GetFilter<FrzProcessRegistrationCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzProcessRegistration_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                , SqlHelper.SqlParameter("BeginDate", usr.BeginDate)
                , SqlHelper.SqlParameter("endDate", usr.endDate)
                , SqlHelper.SqlParameter("FprTypeProcess", usr.FprTypeProcess)




                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzProcessRegistrationCE> list = ObjContext.Translate<FrzProcessRegistrationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public FrzProcessRegistrationCE FrzProcessRegistration_S(FrzProcessRegistrationCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzProcessRegistration_S"
                , SqlHelper.SqlParameter("FprID", dt.FprID)
                );

            FrzProcessRegistrationCE list = ObjContext.Translate<FrzProcessRegistrationCE>(reader).FirstOrDefault();
            reader.NextResult();

            if (list != null)
            {
                list.DataProcessRegistrationDetail = ObjContext.Translate<FrzProcessRegistrationDetailCE>(reader).ToList();
                reader.NextResult();

                list.DataDiscardReceptionProcess = ObjContext.Translate<FrzDiscardReceptionProcessCE>(reader).ToList();
                reader.NextResult();
            }

            return list;
        }


        #region Obtener todos los saldos que son para verde proceso
        public List<FrzDiscardReceptionProcessCE> FrzDiscardReceptionProcess_Search(FrzDiscardReceptionProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzDiscardReceptionProcess_Search",
                    SqlHelper.SqlParameter("TypeDiscard", obj.TypeDiscard)
                );

            return ObjContext.Translate<FrzDiscardReceptionProcessCE>(reader).ToList();
        }
        #endregion

    }
}
