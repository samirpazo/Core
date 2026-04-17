using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;

namespace SunExpert.Logistics.RepositoryInterface.Repository
{
    public partial interface ILogisticsRepository
    {
        #region Paginado
        DataTableAdapter LgsReferralGuide_P(DataTableRequest dr);
        List<LgsReferralGuideDetailCE> LgsReferralGuideDetail_L(LgsReferralGuideCE guide);
        LgsReferralGuideCE LgsReferralGuideGenerateSerieNumber_U(LgsReferralGuideCE obj);
        DataTable LgsReferralGuidePDF(LgsReferralGuideCE obj);
        #endregion

        #region Obtener documentos relacionados
        List<LgsReferralGuideRelatedDocumentCE> LgsReferralGuideRelatedDocument_List(LgsReferralGuideCE guide);
        #endregion

        #region Obtener lista para vehiculos
        List<LgsReferralGuideVehicleCE> LgsReferralGuideVehicle_List(LgsReferralGuideCE obj);
        #endregion

        #region Obtener todos los conductores
        List<LgsReferralGuideDriverCE> LgsReferralGuideDriver_List(LgsReferralGuideCE obj);
        #endregion
    }
}
