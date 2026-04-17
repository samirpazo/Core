using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        public DataTableAdapter LgsRequirementDetail_Authorize(DataTableRequest dr)
        {
            LgsRequirementDetailCE obj = dr.GetFilter<LgsRequirementDetailCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                  , "LgsRequirementDetail_Authorize"
                  , SqlHelper.SqlParameter("Length", dr.length)
                  , SqlHelper.SqlParameter("Start", dr.start)
                  , SqlHelper.SqlParameter("Column", dr.orderColumn)
                  , SqlHelper.SqlParameter("Dir", dr.orderDir)
                  , SqlHelper.SqlParameter("Search", dr.searchText)
                  , SqlHelper.SqlParameter("TypeRequirement", obj.TypeRequirement)
                  , SqlHelper.SqlParameter("AreID", obj.AreID)
                  , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                  , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                  , SqlHelper.SqlParameter("ItmsGrpCod", obj.ItmsGrpCod)
                  , SqlHelper.SqlParameter("ItemsCod", obj.ItemsCod)
                  , SqlHelper.SqlParameter("TypePriority", obj.TypePriority)
              );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<LgsRequirementDetailCE> list = ObjContext.Translate<LgsRequirementDetailCE>(reader).ToList();
            DataTableAdapter da = new DataTableAdapter(0, list, list.Count);

            return da;
        }
        public List<LgsRequirementDetailCE> LgsRequirementDetail_ByReq(LgsRequirementCE req)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirementDetail_ByRequirement"
               , SqlHelper.SqlParameter("ReqID", req.ReqID)
           );

            return ObjContext.Translate<LgsRequirementDetailCE>(reader).ToList();

        }
        public DataTableAdapter LgsRequirementDetail_Pagination(DataTableRequest dr)
        {
            LgsRequirementDetailCE obj = dr.GetFilter<LgsRequirementDetailCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirementDetail_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("ReqID", obj.ReqID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsRequirementDetailCE>(reader).ToList(), rt);

            return da;
        }
        public DataTable LgsRequirementAuthorizeReport(LgsRequirementDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirementDetail_AuthorizeReport"
                     , SqlHelper.SqlParameter("TypeRequirement", obj.TypeRequirement)
                          , SqlHelper.SqlParameter("AreID", obj.AreID)
               , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                , SqlHelper.SqlParameter("EndDate ", obj.EndDate)
               , SqlHelper.SqlParameter("ItmsGrpCod", obj.ItmsGrpCod)
               , SqlHelper.SqlParameter("TypePriority", obj.TypePriority)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

    }
}
