using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzCtnProcessContainers_P(DataTableRequest dt)
        {
            FrzCtnProcessContainers usr = dt.GetFilter<FrzCtnProcessContainers>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCtnProcessContainers_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzCtnProcessContainersCE> list = ObjContext.Translate<FrzCtnProcessContainersCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzCtnProcessContainersCE> FrzCtnProcessContainers_L(FrzCtnProcessContainers obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this
            , "FrzCtnProcessContainers_L"
            , SqlHelper.SqlParameter("FpcArea", obj.FpcArea)
            );

            return ObjContext.Translate<FrzCtnProcessContainersCE>(reader).ToList();
        }

        public FrzCtnProcessEntryContainers FrzCtnProcessContainers_Savecarcontainer(FrzCtnProcessEntryContainers frz)
        {

            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzCtnProcessContainersCar_U"
                , SqlHelper.SqlParameter("FasID", frz.FasID)
                , SqlHelper.SqlParameter("FpcID", frz.FpcID)
                , SqlHelper.SqlParameter("SecStatus", frz.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", frz.UsrCreateID)
                , SqlHelper.SqlParameter("UsrUpdateID", frz.UsrUpdateID)
                , SqlHelper.SqlParameter("IncomeTemp", frz.IncomeTemp));


            return frz;
        }

        public List<FrzCtnProcessContainersCarCE> FrzCtnProcessContainers_L(int FpcID)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this
            , "FrzCtnProcessContainersDetails_L",
            SqlHelper.SqlParameter("FpcID", @FpcID));

            List<FrzCtnProcessContainersCarCE> list = ObjContext.Translate<FrzCtnProcessContainersCarCE>(reader).ToList();
            return list;
        }

        public FrzCtnProcessContainersCarCE FrzCtnProcessContainersCar_Transfers(FrzCtnProcessContainersCarCE frz)
        {

            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzCtnProcessContainersCar_Transfers"

                , SqlHelper.SqlParameter("FpcID", frz.FpcID)
                , SqlHelper.SqlParameter("FasID", frz.FasID)
                , SqlHelper.SqlParameter("PccID", frz.PccID)
                , SqlHelper.SqlParameter("UsrCreateID", frz.UsrCreateID)
                , SqlHelper.SqlParameter("UsrUpdateID", frz.UsrUpdateID)
                , SqlHelper.SqlParameter("IncomeTemp", frz.IncomeTemp));


            return frz;
        }

    }
}
