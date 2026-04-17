using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.Logistics.ServiceInterface
{
    public partial interface ILogisticsService
    {
        #region Guardar
        LgsReferralGuide LgsReferralGuide_Save(LgsReferralGuide obj);
        LgsReferralGuideCE LgsReferralGuideGenerateSerieNumber_U(LgsReferralGuideCE obj);
        DataTable LgsReferralGuidePDF(LgsReferralGuideCE obj);
        #endregion

        #region Paginado
        DataTableAdapter LgsReferralGuide_P(DataTableRequest dr);
        List<LgsReferralGuideDetailCE> LgsReferralGuideDetail_L(LgsReferralGuideCE guide);
        #endregion

        #region Obtener documentos relacionados
        List<LgsReferralGuideRelatedDocumentCE> LgsReferralGuideRelatedDocument_List(LgsReferralGuideCE guide);
        #endregion

        #region actualizar estado segun facele
        LgsReferralGuide updateStateFacele(LgsReferralGuide guide, string path, int RegNumber);
        #endregion

        #region Consultar estado SUNAT
        LgsReferralGuideResponseSunatCE getStatusGuideSunat(LgsReferralGuide guide, int RegNumber);
        LgsReferralGuideResponseFacele downloadGuideFacele(LgsReferralGuideFilter flt);
        byte[] getXmlGuideFacele(LgsReferralGuideCE guide);
        string getUrlSunatGuideFacele(LgsReferralGuideCE guide);
        #endregion

        #region Obtener lista para vehiculos
        List<LgsReferralGuideVehicleCE> LgsReferralGuideVehicle_List(LgsReferralGuideCE obj);
        #endregion

        #region Obtener todos los conductores
        List<LgsReferralGuideDriverCE> LgsReferralGuideDriver_List(LgsReferralGuideCE obj);
        #endregion

        #region Estructura de guías para asistencia tecnica
        ReferralGuideXml LgsStructureGuideAT(LgsReferralGuideCE obj, LgsReferralGuideCE guide, GenCompanyCE company, List<LgsReferralGuideDetailCE> details);
        #endregion

        #region Estructura de guías para logistica
        ReferralGuideXml LgsStructureGuideLogistic(LgsReferralGuideCE obj, LgsReferralGuideCE guide, GenCompanyCE company, List<LgsReferralGuideDetailCE> details);
        #endregion

        #region Estructura de guías para Comercial
        ReferralGuideXml LgsStructureGuideComex(LgsReferralGuideCE obj, LgsReferralGuideCE guide, GenCompanyCE company, List<LgsReferralGuideDetailCE> details, List<LgsReferralGuideRelatedDocumentCE> documentsrelation);
        #endregion

    }
}
