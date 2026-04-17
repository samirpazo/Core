using System.Data;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTable PrfReport_BRIX_R(PrfTurnCE obj)
        {
            if (obj.TypeCultive == 3)
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "PrfReport_BRIX_P"
                   , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                   , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               );

                DataTable rt = new DataTable();
                rt.Load(reader);
                return rt;
            }
            else
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "PrfReport_BRIX"
                   , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                   , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               );

                DataTable rt = new DataTable();
                rt.Load(reader);
                return rt;
            }


        }
        public DataTable PrfReportReceptionFresh_QualityMaterial_R(PrfTurnCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "PrfReportReceptionFresh_QualityMaterial"
               , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
               , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable PrfReport_EntryMaterial(PrfTurnCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "PrfReport_EntryMaterial"
               , SqlHelper.SqlParameter("TrnID", obj.TrnID)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

    }
}
