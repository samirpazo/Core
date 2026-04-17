using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {

        public DataTableAdapter LgsRequirement_FlowChart_P(DataTableRequest dr)
        {
            LgsRequirementCE obj = dr.GetFilter<LgsRequirementCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "Requeriment_FlowChart_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
               , SqlHelper.SqlParameter("EndDate", obj.EndDate)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
                  , SqlHelper.SqlParameter("TypeRequirement", obj.TypeRequirement)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsRequirementCE>(reader).ToList(), rt);

            return da;
        }

        public List<LgsOrderPurchaseCE> detailByOrder(LgsOrderPurchaseCE Ord)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsOrderPurchase_Flow_L"
               , SqlHelper.SqlParameter("OrdID", Ord.OrdID)
           );

            return ObjContext.Translate<LgsOrderPurchaseCE>(reader).ToList();

        }
        public List<LgsOrderOporCE> DetailOporByDoc(LgsOrderOporCE Ord)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsGetSunsOrderDetail_L"
               , SqlHelper.SqlParameter("DocEntry", Ord.DocEntry)
           );

            return ObjContext.Translate<LgsOrderOporCE>(reader).ToList();

        }
        public List<LgsOrderOporCE> DetailBillByDoc(LgsOrderOporCE Ord)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsBillDetail_FlujoByDocNum"
               , SqlHelper.SqlParameter("DocNum", Ord.DocNum)
           );

            return ObjContext.Translate<LgsOrderOporCE>(reader).ToList();

        }

    }
}
