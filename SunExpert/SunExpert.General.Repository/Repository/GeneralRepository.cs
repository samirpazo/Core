using System.Collections.Generic;
using System.Data;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralRepository : RepositoryDev, IGeneralRepository
    {

        #region Variables
        protected GeneralContext _DbContext;
        #endregion

        #region Constructor
        public GeneralRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (GeneralContext)context;
        }
        #endregion

        #region Campañas por área
        public DataTableAdapter GenCampaignArea_P(DataTableRequest dt)
        {
            return _DbContext.GenCampaignArea_P(dt);
        }
        #endregion

        public List<GenPaymentSlipsCE> GenPaymentSlips_List(string PrsDocumentNumber, int PspReceived)
        {
            return _DbContext.GenPaymentSlips_List(PrsDocumentNumber, PspReceived);
        }
        
        public GenPaymentSlipsCE GenPaymentSlips_U(GenPaymentSlipsUpdate obj)
        {
            return _DbContext.GenPaymentSlips_U(obj);
        }

        #region Paginación de compañia
        public DataTableAdapter GenCompany_P(DataTableRequest dt)
        {
            return _DbContext.GenCompany_P(dt);
        }
        #endregion

        #region Buscar compañia por Ruc
        public GenCompanyCE GenCompany_SearchByRuc(GenCompanyCE filter)
        {
            return _DbContext.GenCompany_SearchByRuc(filter);
        }
        #endregion

        #region Listar observaciondes por puesto
        public List<GenPositionObservationCE> GenPositionObservation_L(GenPositionObservationFilter filter)
        {
            return _DbContext.GenPositionObservation_L(filter);
        }

        public List<GenPositionFunctionRecordCE> GenPositionObservation_L_R(GenPositionFunctionRecordCE filter)
        {
            return _DbContext.GenPositionObservation_L_R(filter);
        }
        public List<GenPositionReportRecordCE> GenPositionreport_L_R(GenPositionReportRecordCE filter)
        {
            return _DbContext.GenPositionreport_L_R(filter);
        }
        public List<GenPositionIndicatorRecordCE> GenPositionIndicator_L_R(GenPositionIndicatorRecordCE filter)
        {
            return _DbContext.GenPositionIndicator_L_R(filter);
        }

        public List<GenPositionProfileRecordCE> GenPositionProfile_L_R(GenPositionProfileRecordCE filter)
        {
            return _DbContext.GenPositionProfile_L_R(filter);
        }

        #endregion

        #region GenDefinition

        public DataTableAdapter GenDefinitionByPagination(DataTableRequest dt)
        {
            return _DbContext.GenDefinitionByPagination(dt);
        }
        public List<GenDefinition> GenDefinitionList()
        {
            return _DbContext.GenDefinitionList();
        }
        #endregion

        #region GenDefinitionDetail
        public DataTableAdapter GenDefinitionDetailByPagination(DataTableRequest dt, GenDefinitionDetailCE ded)
        {
            return _DbContext.GenDefinitionDetailByPagination(dt, ded);
        }
        public List<GenDefinitionDetailCE> GenDefinitionDetailCEByGroup(GenDefinitionDetailCE ded)
        {
            return _DbContext.GenDefinitionDetailCEByGroup(ded);
        }

        #endregion

        #region GenDefinitionGroup
        public DataTableAdapter GenDefinitionGroupByPagination(DataTableRequest dt)
        {
            return _DbContext.GenDefinitionGroupByPagination(dt);
        }

        #endregion

        #region GenCampaign
        public DataTableAdapter GenCampaignByPagination(DataTableRequest dt)
        {
            return _DbContext.GenCampaignByPagination(dt);
        }
        #endregion

        #region GenNumeration
        public DataTableAdapter GenNumerationByPagination(DataTableRequest dt)
        {
            return _DbContext.GenNumerationByPagination(dt);
        }
        public List<GenGenericTypeCE> GenGenericTypeByTablesNoNumeration()
        {
            return _DbContext.GenGenericTypeByTablesNoNumeration();
        }
        #endregion

        #region GenNumerationDocument
        public DataTableAdapter GenNumerationDocumentByPagination(DataTableRequest dt)
        {
            return _DbContext.GenNumerationDocumentByPagination(dt);
        }
        public GenNumerationDocumentCE GenNumerationDocumentCurrent(GenNumerationDocumentCE obj)
        {
            return _DbContext.GenNumerationDocumentCurrent(obj);
        }
        #endregion

        #region GenParameter
        public DataTableAdapter GenParameterByPagination(DataTableRequest dt)
        {
            return _DbContext.GenParameterByPagination(dt);
        }

        public GenParameterCE GenParameter_Search(GenParameterFilter obj)
        {
            return _DbContext.GenParameter_Search(obj);
        }

        #region Obtener parametros en lista por nombre
        public List<GenParameterCE> GenParameter_SearchList(string parameters)
        {
            return _DbContext.GenParameter_SearchList(parameters);
        }
        #endregion

        #endregion

        #region GenGenericType
        public List<GenGenericTypeCE> GenCompanyComponent(int sisid)
        {
            return _DbContext.GenCompanyComponent(sisid);
        }
        public List<GenGenericTypeCE> GenCompanySystem(int SitID)
        {
            return _DbContext.GenCompanySystem(SitID);
        }
        public List<GenGenericTypeCE> GenCompanySituation()
        {
            return _DbContext.GenCompanySituation();
        }
        public List<GenGenericTypeCE> GenProjects()
        {
            return _DbContext.GenProjects();
        }

        public List<GenGenericTypeCE> GenCampaigns()
        {
            return _DbContext.GenCampaigns();
        }
        public List<GenGenericTypeCE> GenCampaignsSe()
        {
            return _DbContext.GenCampaignsSe();
        }
        public List<GenGenericTypeCE> GenCampaignsArea(byte TypeArea, byte TypeCultive)
        {
            return _DbContext.GenCampaignsArea(TypeArea, TypeCultive);
        }
        public List<GenGenericTypeCE> GenZone()
        {
            return _DbContext.GenZones();
        }
        public List<GenGenericTypeCE> GenDistrict(string Province, string SearchText)
        {
            return _DbContext.GenDistrict(Province, SearchText);
        }
        public List<GenGenericTypeCE> GenDepartment()
        {
            return _DbContext.GenDepartment();
        }
        public List<GenGenericTypeCE> GenProvince(string Department, string SearchText)
        {
            return _DbContext.GenProvince(Department, SearchText);
        }
        public List<GenGenericTypeCE> GenNationality()
        {
            return _DbContext.GenNationality();
        }
        public List<GenGenericTypeCE> GenSearchPosition(string search, int AreID)
        {
            return _DbContext.GenSearchPosition(search, AreID);
        }
        public List<GenGenericTypeCE> GenSearchArea(byte TypeArea, string search)
        {
            return _DbContext.GenSearchArea(TypeArea, search);
        }
        public List<GenGenericTypeCE> GenAreaScire(string search)
        {
            return _DbContext.GenAreaScire(search);
        }
        public List<GenGenericTypeCE> GenSearchCenterCost(string search, byte TypeCost)
        {
            return _DbContext.GenSearchCenterCost(search, TypeCost);
        }
        public List<GenGenericTypeCE> GenSearchBusinessLine(GenGenericTypeFilterCE filter)
        {
            return _DbContext.GenSearchBusinessLine(filter);
        }
        public List<GenGenericTypeCE> GenPropertySettings(string Search)
        {
            return _DbContext.GenPropertySettings(Search);
        }
        public List<GenGenericTypeCE> GenPropertySettingsTables()
        {
            return _DbContext.GenPropertySettingsTables();
        }
        public List<GenGenericTypeCE> GenPropertySettingsParameters(string Search)
        {
            return _DbContext.GenPropertySettingsParameters(Search);
        }
        //public List<GenGenericTypeCE> GenSearchPosition(string search)
        //{
        //    return _DbContext.GenSearchPosition(search);
        //}
        public List<GenGenericTypeCE> GenGenericType_ArticlesGroup()
        {
            return _DbContext.GenGenericType_ArticlesGroup();
        }
        //ingrid rubro articulos
        public List<GenGenericTypeCE> GenGenericType_ArticlesItems()
        {
            return _DbContext.GenGenericType_ArticlesItems();
        }
        //fin ingrid rubro articulos
        #endregion

        #region GenPosition
        public List<GenLaborRegimeCE> GenLaborRegimeList()
        {
            return _DbContext.GenLaborRegimeList();
        }
        public DataTableAdapter GenPositionByPagination(DataTableRequest dt)
        {
            return _DbContext.GenPositionByPagination(dt);
        }
        public GenPositionCriticCE GenPositionByID(int PstID)
        {
            return _DbContext.GenPositionByID(PstID);
        }
        public GenPositionCE GenPositionRecord(int PstID)
        {
            return _DbContext.GenPositionRecord(PstID);
        }
        public GenPositionCE GenPositionReport(GenPositionCE obj)
        {
            return _DbContext.GenPositionReport(obj);
        }
        public List<GenPositionCE> GenPositionsOrganization(byte TypePosition)
        {
            return _DbContext.GenPositionsOrganization(TypePosition);
        }
        public GenPositionCE GenPositionParent(GenPositionCE obj)
        {
            return _DbContext.GenPositionParent(obj);
        }
        public DataTable GenPositionsExport()
        {
            return _DbContext.GenPositionsExport();
        }
        #endregion

        #region GenPositionFunctions
        public DataTableAdapter GenPositionFunctionByPagination(DataTableRequest dt)
        {
            return _DbContext.GenPositionFunctionByPagination(dt);
        }
        public List<GenPositionFunctionCE> GenPositionFunctionsPrincipal(GenPosition obj)
        {
            return _DbContext.GenPositionFunctionsPrincipal(obj);
        }
        #endregion

        #region GenPositionProfiles
        public DataTableAdapter GenPositionProfileByPagination(DataTableRequest dt, GenPosition obj)
        {
            return _DbContext.GenPositionProfileByPagination(dt, obj);
        }
        public List<GenPositionProfileCE> GenPositionProfilesDetail(GenPosition obj, int group)
        {
            return _DbContext.GenPositionProfilesDetail(obj, group);
        }
        public List<GenPositionReportCE> GenPositionReports(GenPosition obj)
        {
            return _DbContext.GenPositionReports(obj);
        }
        #endregion

        #region GenPositionReport
        public DataTableAdapter GenPositionReportByPagination(DataTableRequest dt, GenPosition obj)
        {
            return _DbContext.GenPositionReportByPagination(dt, obj);
        }
        #endregion

        #region GenPositionWorkingConditions
        public DataTableAdapter GenPositionWorkingConditionByPagination(DataTableRequest dt, GenPosition obj)
        {
            return _DbContext.GenPositionWorkingConditionByPagination(dt, obj);
        }
        #endregion

        #region GenPositionBackground
        public DataTableAdapter GenPositionBackgroundByPagination(DataTableRequest dt, GenPosition obj)
        {
            return _DbContext.GenPositionBackgroundByPagination(dt, obj);
        }
        #endregion

        #region GenPersonIndicator

        public DataTableAdapter GenPositionIndicatorP(DataTableRequest dt)
        {
            return _DbContext.GenPositionIndicatorP(dt);
        }
        #endregion

        #region GenPerson
        public DataTableAdapter GenPersonByPagination(DataTableRequest dt, int Parameter, int Status)
        {
            return _DbContext.GenPersonByPagination(dt, Parameter, Status);
        }
        public GenPersonCE GenPersonCE(GenPersonCE obj)
        {
            return _DbContext.GenPersonCE(obj);
        }
        public GenPersonCE GenPersonNaturaCE(GenPersonCE obj)
        {
            return _DbContext.GenPersonNaturaCE(obj);
        }
        public GenPersonCE GenPersonCEByID(int ID)
        {
            return _DbContext.GenPersonCEByID(ID);
        }
        public GenNaturalPersonCE GenNaturalPersonCEDocument(string document)
        {
            return _DbContext.GenNaturalPersonCEDocument(document);
        }
        public GenNaturalPersonCE GenNaturalPersonCEByID(GenPersonCE obj)
        {
            return _DbContext.GenNaturalPersonCEByID(obj);
        }
        public GenJuridicPersonCE GenJuridicPersonCEByID(GenPersonCE obj)
        {
            return _DbContext.GenJuridicPersonCEByID(obj);
        }
        public GenPersonCE GenPersonCEByWorker(GenPersonCE obj)
        {
            return _DbContext.GenPersonCEByWorker(obj);
        }
        public GenNaturalPersonDriverCE GenNaturalPersonDriverCEByNaturalPerson(GenNaturalPersonDriverCE obj)
        {
            return _DbContext.GenNaturalPersonDriverCEByNaturalPerson(obj);
        }

        public List<GenPersonListCE> Person_List(int PrsID, string Search)
        {
            return _DbContext.Person_List(PrsID, Search);
        }

        #endregion

        #region Area
        public DataTableAdapter GenArea_P(DataTableRequest dt)
        {
            return _DbContext.GenArea_P(dt);
        }
        public DataTable GenArea_R(GenAreaCE dt)
        {
            return _DbContext.GenArea_R(dt);
        }
        public List<GenAreaCE> GenArea_List(byte TypeArea, string Search)
        {
            return _DbContext.GenArea_List(TypeArea, Search);
        }
        public DataTable GenArea_SaveMassive(GenAreaCE obj)
        {
            return _DbContext.GenArea_SaveMassive(obj);
        }
        #endregion

        #region Property
        public DataTableAdapter GenPropertySettings_P(DataTableRequest dt)
        {
            return _DbContext.GenPropertySettings_P(dt);
        }
        #endregion

        #region ZONE company - system - component
        public DataTableAdapter GenSystemComponent_P(DataTableRequest dt)
        {
            return _DbContext.GenSystemComponent_P(dt);
        }
        public DataTableAdapter GenZoneCompany_P(DataTableRequest dt)
        {
            return _DbContext.GenZoneCompany_P(dt);

        }
        public DataTableAdapter GenSystem_P(DataTableRequest dt)
        {
            return _DbContext.GenSystem_P(dt);
        }
        //inicio ingrid
        public DataTable GenZoneCompanyReportReceive()
        {
            return _DbContext.GenZoneCompanyReportReceive();
        }
        //fin ingrid

        #endregion
        #region Report
        public DataTable GenPositionsReportExport(GenPositionCE obj)
        {
            return _DbContext.GenPositionsReportExport(obj);
        }
        #endregion

        #region GenPosition_SaveMassive
        public DataTable GenPosition_SaveMassive(GenPositionCE obj)
        {
            return _DbContext.GenPosition_SaveMassive(obj);
        }
        #endregion
        public List<GenGenericTypeCE> GenLocation(string Search, bool isPrimary)
        {
            return _DbContext.GenLocation(Search, isPrimary);
        }
        public List<GenGenericTypeCE> GenTransaction(string Search)
        {
            return _DbContext.GenTransaction(Search);
        }
        #region Purchase

        public DataTableAdapter GenPurchase_P(DataTableRequest dr)
        {
            return _DbContext.GenPurchase_P(dr);
        }
        #endregion

        #region Profession

        public DataTableAdapter GenProfession_P(DataTableRequest dr)
        {
            return _DbContext.GenProfession_P(dr);
        }
        public List<GenProfession> GenProfessionList(GenProfessionFilter obj)
        {
            return _DbContext.GenProfessionList(obj);
        }
        #endregion

        #region Send Message
        public GenSendMessageCE GenSendMessage_S()
        {
            return _DbContext.GenSendMessage_S();
        }
        #endregion

        #region WhatsApp - Paginated
        public DataTableAdapter GenWhatsApp_P(DataTableRequest dt)
        {
            return _DbContext.GenWhatsApp_P(dt);
        }
        #endregion


        #region Person Zona
        public List<GenPersonZonCE> GenPersonZon_List(string Search)
        {
            return _DbContext.GenPersonZon_List(Search);
        }

        public List<GenPersonSubZon> GenPersonSubZon_List(int PszZonID)
        {
            return _DbContext.GenPersonSubZon_List(PszZonID);
        }
        #endregion

        #region GenPersonVisitPagination
        public DataTableAdapter GenPersonVisit_P(DataTableRequest dt)
        {
            return _DbContext.GenPersonVisit_P(dt);
        }
        #endregion

        #region GenPerson Visit Por Doc y Fecha
        public List<GenPersonVisitCE> GenPersonVisit_ByDocAndDate(GenPersonVisitFilter obj)
        {
            return _DbContext.GenPersonVisit_ByDocAndDate(obj);
        }
        #endregion

        #region GenServiceResponsability
        public List<GenServiceResponsability> GenServiceResponsability_L()
        {
            return _DbContext.GenServiceResponsability_L();
        }
        public DataTableAdapter GenServiceResponsability_P(DataTableRequest dtr)
        {
            return _DbContext.GenServiceResponsability_P(dtr);
        }

        public DataTableAdapter GenPositionTrainings_P(DataTableRequest dtr)
        {
            return _DbContext.GenPositionTrainings_P(dtr);
        }
        #endregion

        public List<GenParameterCE> GenParameter_Listoptions(GenParameterCE obj)
        {
            return _DbContext.GenParameter_Listoptions(obj);
        }

        public List<GenParameterPermissionUser> ParameterPermissionUser_L(GenParameterPermissionUser obj)
        {
            return _DbContext.ParameterPermissionUser_L(obj);
        }

        #region GenScrud
        public List<GenScrud> GenScrud_L(GenScrudFilter obj)
        {
            return _DbContext.GenScrud_L(obj);
        }
        #endregion

        public List<GenGenericTypeCE> GenAssignedProject(int TkpID, string search)
        {
            return _DbContext.GenAssignedProject(TkpID, search);
        }

        #region Push Notifications
        public void PushNotification_Register(PushNotification obj)
        {
            _DbContext.PushNotification_Register(obj);
        }
        #endregion
        public GenCampaignDatesCE GenCampaignDates(int CmpID)
        {
            return _DbContext.GenCampaignDates(CmpID);
        }

        #region GenPushNotificationsCollaborator
        public GenPushNotificationsCollaborator GenPushNotificationsCollaborator_ByDNI(string ColDNI)
        {
           return _DbContext.GenPushNotificationsCollaborator_ByDNI(ColDNI);
        }
        #endregion
        public GenPositionProfileAllCE GenPositionProfileCE_PO(int PstID)
        {
            return _DbContext.GenPositionProfileCE_PO(PstID);
        }
        public GenPositionCE GenPosition_StructureDetailByPstID(int PstID)
        {
            return _DbContext.GenPosition_StructureDetailByPstID(PstID);
        }

        public GenPositionCE GenPosition_GetPositionDescriptionByPstID(int PstID)
        {
            return _DbContext.GenPosition_GetPositionDescriptionByPstID(PstID);
        }

        public GenPositionPrintPackageCE GenPosition_PrintPackage(int ReqID, int PstID, string printType)
        {
            return _DbContext.GenPosition_PrintPackage(ReqID, PstID, printType);
        }

    }
}
