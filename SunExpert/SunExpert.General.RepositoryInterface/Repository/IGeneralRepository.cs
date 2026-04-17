using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.General.RepositoryInterface
{
    public partial interface IGeneralRepository : IRepositoryDev
    {
        #region Campañas por área
        DataTableAdapter GenCampaignArea_P(DataTableRequest dt);
        #endregion

        List<GenPaymentSlipsCE> GenPaymentSlips_List(string PrsDocumentNumber, int PspReceived);
        GenPaymentSlipsCE GenPaymentSlips_U(GenPaymentSlipsUpdate obj);

        #region Listar observaciondes por puesto
        List<GenPositionObservationCE> GenPositionObservation_L(GenPositionObservationFilter filter);
        List<GenPositionFunctionRecordCE> GenPositionObservation_L_R(GenPositionFunctionRecordCE filter);
        List<GenPositionReportRecordCE> GenPositionreport_L_R(GenPositionReportRecordCE filter);
        List<GenPositionIndicatorRecordCE> GenPositionIndicator_L_R(GenPositionIndicatorRecordCE filter);
        List<GenPositionProfileRecordCE> GenPositionProfile_L_R(GenPositionProfileRecordCE filter);
        #endregion

        #region Paginación de compañia
        DataTableAdapter GenCompany_P(DataTableRequest dt);
        #endregion

        #region Buscar compañia por Ruc
        GenCompanyCE GenCompany_SearchByRuc(GenCompanyCE filter);
        #endregion

        #region GenArea
        DataTableAdapter GenArea_P(DataTableRequest dt);
        List<GenAreaCE> GenArea_List(byte TypeArea, string Search);
        DataTable GenArea_SaveMassive(GenAreaCE obj);
        DataTable GenArea_R(GenAreaCE obj);
        #endregion

        #region GenDefinition
        DataTableAdapter GenDefinitionByPagination(DataTableRequest dt);
        List<GenDefinition> GenDefinitionList();
        #endregion

        #region GenDefinitionDetail
        DataTableAdapter GenDefinitionDetailByPagination(DataTableRequest dt, GenDefinitionDetailCE ded);
        List<GenDefinitionDetailCE> GenDefinitionDetailCEByGroup(GenDefinitionDetailCE obj);
        #endregion

        #region GenDefinitionGroup
        DataTableAdapter GenDefinitionGroupByPagination(DataTableRequest dt);
        #endregion

        #region GenCampaign
        DataTableAdapter GenCampaignByPagination(DataTableRequest dt);
        #endregion

        #region GenNumeration

        List<GenGenericTypeCE> GenGenericTypeByTablesNoNumeration();
        DataTableAdapter GenNumerationByPagination(DataTableRequest dt);
        #endregion

        #region GenNumerationDocument
        DataTableAdapter GenNumerationDocumentByPagination(DataTableRequest dt);
        GenNumerationDocumentCE GenNumerationDocumentCurrent(GenNumerationDocumentCE obj);

        #endregion

        #region GenParameter
        DataTableAdapter GenParameterByPagination(DataTableRequest dt);
        GenParameterCE GenParameter_Search(GenParameterFilter obj);

        #region Obtener parametros en lista por nombre
        List<GenParameterCE> GenParameter_SearchList(string parameters);
        #endregion
        #endregion

        #region GenGenericType    
        List<GenGenericTypeCE> GenGenericType_ArticlesGroup();
        //ingrid rubro articulos
        List<GenGenericTypeCE> GenGenericType_ArticlesItems();
        //fin ingrid rubro articulos
        List<GenGenericTypeCE> GenLocation(string search, bool isPrimary);
        List<GenGenericTypeCE> GenTransaction(string search);
        List<GenGenericTypeCE> GenCompanyComponent(int SisID);
        List<GenGenericTypeCE> GenCompanySystem(int SitID);
        List<GenGenericTypeCE> GenCompanySituation();
        List<GenGenericTypeCE> GenProjects();
        List<GenGenericTypeCE> GenCampaigns();
        List<GenGenericTypeCE> GenCampaignsSe();
        List<GenGenericTypeCE> GenCampaignsArea(byte TypeArea, byte TypeCultive);
        List<GenGenericTypeCE> GenDepartment();
        List<GenGenericTypeCE> GenProvince(string DepartmentUbigeo, string SearchText);
        List<GenGenericTypeCE> GenDistrict(string ProvinceUbigeo, string SearchText);
        List<GenGenericTypeCE> GenNationality();
        List<GenGenericTypeCE> GenZone();
        List<GenGenericTypeCE> GenSearchCenterCost(string search, byte TypeCost);
        List<GenGenericTypeCE> GenSearchBusinessLine(GenGenericTypeFilterCE filter);
        List<GenGenericTypeCE> GenSearchArea(byte TypeArea, string search);
        List<GenGenericTypeCE> GenAreaScire(string search);
        List<GenGenericTypeCE> GenSearchPosition(string search, int AreID);
        List<GenGenericTypeCE> GenPropertySettings(string search);
        List<GenGenericTypeCE> GenPropertySettingsTables();
        List<GenGenericTypeCE> GenPropertySettingsParameters(string search);
        #endregion

        #region GenPosition
        List<GenLaborRegimeCE> GenLaborRegimeList();
        DataTableAdapter GenPositionByPagination(DataTableRequest dt);
        GenPositionCriticCE GenPositionByID(int PstID);
        GenPositionCE GenPositionRecord(int PstID);
        List<GenPositionCE> GenPositionsOrganization(byte TypePosition);
        GenPositionCE GenPositionParent(GenPositionCE obj);
        DataTable GenPositionsExport();
        List<GenPositionReportCE> GenPositionReports(GenPosition obj);
        GenPositionCE GenPositionReport(GenPositionCE obj);
        #endregion

        #region GenPositionIndicator
        DataTableAdapter GenPositionIndicatorP(DataTableRequest dt);
        #endregion

        #region GenPositionFunctions
        DataTableAdapter GenPositionFunctionByPagination(DataTableRequest dt);
        List<GenPositionFunctionCE> GenPositionFunctionsPrincipal(GenPosition obj);
        #endregion

        #region GenPositionProfiles
        DataTableAdapter GenPositionProfileByPagination(DataTableRequest dt, GenPosition obj);
        List<GenPositionProfileCE> GenPositionProfilesDetail(GenPosition obj, int group);
        #endregion

        #region GenPositionReport
        DataTableAdapter GenPositionReportByPagination(DataTableRequest dt, GenPosition obj);
        #endregion

        #region GenPositionWorkingCondition
        DataTableAdapter GenPositionWorkingConditionByPagination(DataTableRequest dt, GenPosition obj);
        #endregion

        #region GenPositionBackground
        DataTableAdapter GenPositionBackgroundByPagination(DataTableRequest dt, GenPosition obj);
        #endregion

        #region GenPerson

        GenNaturalPersonCE GenNaturalPersonCEDocument(string document);
        GenJuridicPersonCE GenJuridicPersonCEByID(GenPersonCE person);
        GenNaturalPersonCE GenNaturalPersonCEByID(GenPersonCE person);
        DataTableAdapter GenPersonByPagination(DataTableRequest dt, int Parameter, int Status);
        GenPersonCE GenPersonCE(GenPersonCE obj);
        GenPersonCE GenPersonNaturaCE(GenPersonCE obj);
        GenPersonCE GenPersonCEByID(int ID);
        GenPersonCE GenPersonCEByWorker(GenPersonCE obj);
        GenNaturalPersonDriverCE GenNaturalPersonDriverCEByNaturalPerson(GenNaturalPersonDriverCE obj);
        List<GenPersonListCE> Person_List(int PrsID, string Search);

        #endregion

        #region GenProperty
        DataTableAdapter GenPropertySettings_P(DataTableRequest dt);
        #endregion

        #region Report
        DataTable GenPositionsReportExport(GenPositionCE obj);
        #endregion
        #region GenPosition_SaveMassive
        DataTable GenPosition_SaveMassive(GenPositionCE obj);
        #endregion
        #region ZONE company - system - component
        DataTableAdapter GenZoneCompany_P(DataTableRequest dt);
        DataTableAdapter GenSystem_P(DataTableRequest dt);
        DataTableAdapter GenSystemComponent_P(DataTableRequest dt);
        #endregion
        //inicio ingrid
        DataTable GenZoneCompanyReportReceive();
        //fin ingrid
        DataTableAdapter GenPurchase_P(DataTableRequest dr);

        #region Profession
        DataTableAdapter GenProfession_P(DataTableRequest dr);
        #endregion
        List<GenProfession> GenProfessionList(GenProfessionFilter obj);
        #region Send Message
        GenSendMessageCE GenSendMessage_S();
        #endregion

        #region WhatsApp - Paginated
        DataTableAdapter GenWhatsApp_P(DataTableRequest dt);
        #endregion

        #region Person Zona
        List<GenPersonZonCE> GenPersonZon_List(string Search);
        List<GenPersonSubZon> GenPersonSubZon_List(int PszZonID);
        #endregion

        #region GenPersonVisitPaginacion
        DataTableAdapter GenPersonVisit_P(DataTableRequest obj);
        #endregion

        #region GenPerson Visit Por Doc y Fecha
        List<GenPersonVisitCE> GenPersonVisit_ByDocAndDate(GenPersonVisitFilter obj);
        #endregion

        #region GenServiceResponsability
        List<GenServiceResponsability> GenServiceResponsability_L();
        DataTableAdapter GenServiceResponsability_P(DataTableRequest dtr);
        DataTableAdapter GenPositionTrainings_P(DataTableRequest dtr);
        #endregion

        List<GenParameterCE> GenParameter_Listoptions(GenParameterCE obj);
        List<GenParameterPermissionUser> ParameterPermissionUser_L(GenParameterPermissionUser obj);

        #region GenScrud
        List<GenScrud> GenScrud_L(GenScrudFilter obj);
        #endregion

        List<GenGenericTypeCE> GenAssignedProject(int TkpID, string search);

        // Push Notifications
        void PushNotification_Register(PushNotification obj);
        GenCampaignDatesCE GenCampaignDates(int CmpID);

        #region GenPushNotificationsCollaborator        
        GenPushNotificationsCollaborator GenPushNotificationsCollaborator_ByDNI(string ColDNI);
        #endregion
        GenPositionProfileAllCE GenPositionProfileCE_PO(int PstID);
        GenPositionCE GenPosition_StructureDetailByPstID(int PstID);
        GenPositionCE GenPosition_GetPositionDescriptionByPstID(int PstID);
        GenPositionPrintPackageCE GenPosition_PrintPackage(int ReqID, int PstID, string printType);
    }
}
