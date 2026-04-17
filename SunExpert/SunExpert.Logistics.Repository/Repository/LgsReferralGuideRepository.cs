using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;

namespace SunExpert.Logistics.Repository.Repository
{
    public partial class LogisticsRepository
    {

        #region paginado
        public DataTableAdapter LgsReferralGuide_P(DataTableRequest dt)
        {
            return _DbContext.LgsReferralGuide_P(dt);
        }
        #endregion

        #region Obtener todos los detalles de la guía
        public List<LgsReferralGuideDetailCE> LgsReferralGuideDetail_L(LgsReferralGuideCE guide)
        {
            return _DbContext.LgsReferralGuideDetail_L(guide);
        }
        #endregion

        #region Generar el correlativo para la guia
        public LgsReferralGuideCE LgsReferralGuideGenerateSerieNumber_U(LgsReferralGuideCE obj)
        {
            return _DbContext.LgsReferralGuideGenerateSerieNumber_U(obj);
        }
        #endregion

        #region Obtener datos para el PDF
        public DataTable LgsReferralGuidePDF(LgsReferralGuideCE obj)
        {
            return _DbContext.LgsReferralGuidePDF(obj);
        }
        #endregion

        #region Obtener documentos relacionados
        public List<LgsReferralGuideRelatedDocumentCE> LgsReferralGuideRelatedDocument_List(LgsReferralGuideCE guide)
        {
            return _DbContext.LgsReferralGuideRelatedDocument_List(guide);
        }
        #endregion

        #region Obtener lista para vehiculos
        public List<LgsReferralGuideVehicleCE> LgsReferralGuideVehicle_List(LgsReferralGuideCE obj)
        {
            return _DbContext.LgsReferralGuideVehicle_List(obj);
        }
        #endregion

        #region Obtener todos los conductores
        public List<LgsReferralGuideDriverCE> LgsReferralGuideDriver_List(LgsReferralGuideCE obj)
        {
            return _DbContext.LgsReferralGuideDriver_List(obj);
        }
        #endregion

    }
}
