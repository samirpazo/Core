using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasWeeklyProjection_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<TasWeeklyProjectionFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasWeeklyProjection_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("CmaID", filter.CmaID)
                , SqlHelper.SqlParameter("PrsSuperviceID", filter.PrsSuperviceID)
                , SqlHelper.SqlParameter("FltID", filter.FltID)
                , SqlHelper.SqlParameter("PdsID", filter.PdsID)
                , SqlHelper.SqlParameter("TypeCultive", filter.TypeCultive)
                , SqlHelper.SqlParameter("VrtID", filter.VrtID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasWeeklyProjectionCE> list = ObjContext.Translate<TasWeeklyProjectionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<TasWeeklyProjectionCE> TasWeeklyProjection_RealVsExpected(int? CmaID = null, int? FltID = null, int? Year = null)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasWeeklyProjection_RealVsExpected"
                , SqlHelper.SqlParameter("CmaID", CmaID)
                , SqlHelper.SqlParameter("FltID", FltID)
                , SqlHelper.SqlParameter("Year", Year)
            );

            var list = ObjContext.Translate<TasWeeklyProjectionCE>(reader).ToList();
            return list;
        }


        public TasAsignmentSuperviceForemanCE FilterSupervice_List(string DocumentNumber)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAsignmentSuperviceFilterDocumentNumber",
                SqlHelper.SqlParameter("@PrsDocumentNumber", DocumentNumber));
            TasAsignmentSuperviceForemanCE list = ObjContext.Translate<TasAsignmentSuperviceForemanCE>(reader).FirstOrDefault();
            return list;
        }

        public DataTable TasWeeklyProjectionReportExcel(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<TasWeeklyProjectionFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
               , "TasWeeklyProjection_Excel"
               , SqlHelper.SqlParameter("CmaID", filter.CmaID)
               , SqlHelper.SqlParameter("FltID", filter.FltID)
               , SqlHelper.SqlParameter("PrsSuperviceID", filter.PrsSuperviceID)
               , SqlHelper.SqlParameter("PdsID", filter.PdsID)
               , SqlHelper.SqlParameter("WptYear", filter.WptYear)
               );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public TasWeeklyProjectionLoteCampaignCE TasWeeklyProjection_LoteCampaign( int FltID , int? CmaID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasWeeklyProjection_LoteCampaign"
                , SqlHelper.SqlParameter("FltID", FltID)
                , SqlHelper.SqlParameter("CmaID", CmaID)
            );

            var list = ObjContext.Translate<TasWeeklyProjectionLoteCampaignCE>(reader).FirstOrDefault();
            return list;
        }


    }
}
