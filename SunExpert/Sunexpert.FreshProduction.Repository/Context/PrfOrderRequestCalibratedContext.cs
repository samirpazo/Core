using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfOrderRequestCalibrated_P(DataTableRequest dt)
        {
            PrfOrderRequestCalibratedCE obj = dt.GetFilter<PrfOrderRequestCalibratedCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "PrfOrderRequestCalibrated_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("BeginDate", obj.BeginDate),
                SqlHelper.SqlParameter("EndDate", obj.EndDate)

                );
            int rp = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfOrderRequestCalibratedCE> list = ObjContext.Translate<PrfOrderRequestCalibratedCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rp);

            return dta;
        }

        #region Order Detail - Search
        public List<PrfOrderRequestCalibratedDetailCE> PrfOrderRequestCalibratedDetail_S(PrfOrderRequestCalibratedDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfOrderRequestCalibratedDetail_S"
                , SqlHelper.SqlParameter("OrcID", obj.OrcID)
            );

            return ObjContext.Translate<PrfOrderRequestCalibratedDetailCE>(reader).ToList();
        }
        #endregion



        #region Obtener las ordenes activas
        public List<PrfOrderRequestCalibratedCE> PrfOrderRequestCalibrated_InProcess()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfOrderRequestCalibrated_InProcess"
                );

            List<PrfOrderRequestCalibratedCE> list = ObjContext.Translate<PrfOrderRequestCalibratedCE>(reader).ToList();
            foreach (var item in list)
            {
                item.PrfOrderRequestCalibratedDetailCEs = this.PrfOrderRequestCalibrated_InProcessDetail(item.OrcID);
            }
            return list;
        }
        #endregion

        #region Obtener los detalles de las ordenes activas
        public List<PrfOrderRequestCalibratedDetailCE> PrfOrderRequestCalibrated_InProcessDetail(int OrcID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfOrderRequestCalibrated_InProcessDetail",
                    SqlHelper.SqlParameter("OrcID", OrcID)
                );

            return ObjContext.Translate<PrfOrderRequestCalibratedDetailCE>(reader).ToList();
        }
        #endregion

    }
}
