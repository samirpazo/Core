using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Filter;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {

        #region Paginacion
        public DataTableAdapter LgsReferralGuide_P(DataTableRequest dr)
        {
            var filter = dr.GetFilter<LgsReferralGuideFilter>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsReferralGuide_P"
                , SqlHelper.SqlParameter("Length", dr.length)
                , SqlHelper.SqlParameter("Start", dr.start)
                , SqlHelper.SqlParameter("Column", dr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dr.orderDir)
                , SqlHelper.SqlParameter("Search", dr.searchText)
                , SqlHelper.SqlParameter("TypeAreGuide", filter.TypeAreGuide)
                , SqlHelper.SqlParameter("UsrID", filter.UsrID)
                , SqlHelper.SqlParameter("DateBegin", filter.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", filter.DateEnd)
                , SqlHelper.SqlParameter("TypeGuide", filter.TypeGuide)
                , SqlHelper.SqlParameter("AreID", filter.AreID)
                , SqlHelper.SqlParameter("RegState", filter.RegState)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsReferralGuideCE>(reader).ToList(), rt);

            return da;
        }

        public List<LgsReferralGuideDetailCE> LgsReferralGuideDetail_L(LgsReferralGuideCE guide)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsReferralGuideDetail_L"
                , SqlHelper.SqlParameter("RegID", guide.RegID)
            );

            return ObjContext.Translate<LgsReferralGuideDetailCE>(reader).ToList();
        }
        #endregion

        #region Generar el correlativo para la guia
        public LgsReferralGuideCE LgsReferralGuideGenerateSerieNumber_U(LgsReferralGuideCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsReferralGuideGenerateSerieNumber_U"
                , SqlHelper.SqlParameter("RegID", obj.RegID)
            );

            return ObjContext.Translate<LgsReferralGuideCE>(reader).FirstOrDefault();
        }
        #endregion

        #region Obtener datos para el pdf
        public DataTable LgsReferralGuidePDF(LgsReferralGuideCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "LgsReferralGuidePdf"
                   , SqlHelper.SqlParameter("RegID", obj.RegID)
               );

            //List<LgsReferralGuideCE> list = ObjContext.Translate<LgsReferralGuideCE>(reader).ToList();

            //return list;
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion

        #region Obtener documentos relacionados
        public List<LgsReferralGuideRelatedDocumentCE> LgsReferralGuideRelatedDocument_List(LgsReferralGuideCE guide)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsReferralGuideRelatedDocument_List"
                , SqlHelper.SqlParameter("RegID", guide.RegID)
            );

            return ObjContext.Translate<LgsReferralGuideRelatedDocumentCE>(reader).ToList();
        }
        #endregion

        #region Obtener lista para vehiculos
        public List<LgsReferralGuideVehicleCE> LgsReferralGuideVehicle_List(LgsReferralGuideCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "LgsReferralGuideVehicle_List"
                    , SqlHelper.SqlParameter("RegID", obj.RegID)
                );

            return ObjContext.Translate<LgsReferralGuideVehicleCE>(reader).ToList();
        }
        #endregion

        #region Obtener todos los conductores
        public List<LgsReferralGuideDriverCE> LgsReferralGuideDriver_List(LgsReferralGuideCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "LgsReferralGuideDriver_List"
                    , SqlHelper.SqlParameter("RegID", obj.RegID)
                );

            return ObjContext.Translate<LgsReferralGuideDriverCE>(reader).ToList();
        }
        #endregion

    }
}
