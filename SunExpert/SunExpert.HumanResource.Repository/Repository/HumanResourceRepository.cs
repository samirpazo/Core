using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.HumanResource.RepositoryInterface.Repository;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository : RepositoryDev, IHumanResourceRepository
    {
        #region Variables
        protected HumanResourceContext _DbContext;
        #endregion


        #region Constructor
        public HumanResourceRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (HumanResourceContext)context;

        }
        #endregion
        public List<HmnOrganizationLevelCE> HmnOrganizationLevel(HmnOrganizationLevelCE parent)
        {
            return _DbContext.HmnOrganizationLevel(parent);
        }

        public List<HmnContractList> HmnContractList_List(string PrsDocumentNumber)
        {
            return _DbContext.HmnContractList_List(PrsDocumentNumber);
        }

        public List<HmnContractListCE> HmnContractList_ListData(HmnContractListCE filter)
        {
            return _DbContext.HmnContractList_ListData(filter);
        }
        public List<HmnContractListCE> HmnContractList_ListConstant(HmnContractListCE filter)
        {
            return _DbContext.HmnContractList_ListConstant(filter);
        }
        public List<HmnContractListCertificated> HmnContractList_ListCertificated(int AgcID)
        {
            return _DbContext.HmnContractList_ListCertificated(AgcID);
        }
        public List<HmnContractListDataCE> HmnContractList_validateGroup(string contractIds, byte TypeLaborDocument)
        {
            return _DbContext.HmnContractList_validateGroup(contractIds, TypeLaborDocument);
        }

        public List<HmnBiometricWorkerFingerPrintCE> HmnBiometricWorkerFingerPrint_L(int NtpID)
        {
            return _DbContext.HmnBiometricWorkerFingerPrint_L(NtpID);
        }

        public bool HmnBiometricWorker_ChangeStatusBiometricWorker(int WkrID, int BieID, int UsrUpdate)
        {
            return _DbContext.HmnBiometricWorker_ChangeStatusBiometricWorker(WkrID, BieID, UsrUpdate);
        }

        public DataTableAdapter HmnOrganizationNoLevel(DataTableRequest dtr)
        {
            return _DbContext.HmnOrganizationNoLevel(dtr);
        }
        public HmnOrganizationLevelCE PositionsOrganizationGraphic(HmnOrganizationLevelCE obj)
        {
            return _DbContext.PositionsOrganizationGraphic(obj);
        }

        #region HmnAdmonition
        public DataTableAdapter HmnAdmonitionByPagination(DataTableRequest dtr, HmnAdmonitionCE obj)
        {
            return _DbContext.HmnAdmonitionByPagination(dtr, obj);
        }
        public HmnAdmonitionCE HmnAdminitionByNtpID(int NtpID)
        {
            return _DbContext.HmnAdminitionByNtpID(NtpID);
        }
        public HmnAdmonitionCE HmnAdmonitionCERecord(HmnAdmonitionCE obj)
        {
            return _DbContext.HmnAdmonitionCERecord(obj);
        }
        public HmnAdmonitionCE HmnAdmonitionCE_Admonition(HmnAdmonitionCE obj)
        {
            return _DbContext.HmnAdmonitionCE_Admonition(obj);
        }
        public DataTable HmnAdmonitionReportReceive(HmnAdmonitionCE obj)
        {
            return _DbContext.HmnAdmonitionReportReceive(obj);
        }
        #endregion

        #region HmnAdmonitionDocument
        public DataTableAdapter HmnAdmonitionDocumentCEByAdmonitionPagination(DataTableRequest dtr)
        {
            return _DbContext.HmnAdmonitionDocumentCEByAdmonitionPagination(dtr);
        }
        #endregion

        #region HmnWorker
        public List<HmnWorkerCE> HmnWorkerCEByList(string workername, byte typepayroll)
        {
            return _DbContext.HmnWorkerCEByList(workername, typepayroll);
        }
        public List<HmnWorkerCE> HmnWorkerCEBirthdayTodayMail(HmnWorkerCE obj)
        {
            return _DbContext.HmnWorkerCEBirthdayTodayMail(obj);
        }
        public List<string> HmnWorkerCE_BirthdayEmailsToPstID(int PstID, int WkrID)
        {
            return _DbContext.HmnWorkerCE_BirthdayEmailsToPstID(PstID, WkrID);
        }

        public DataTable HmnWorkerCEEmployeeBirthday(HmnWorkerCE obj)
        {
            return _DbContext.HmnWorkerCEEmployeeBirthday(obj);
        }
        public DataTableAdapter HmnWorkerByPagination(DataTableRequest dtr)
        {
            return _DbContext.HmnWorkerByPagination(dtr);
        }
        public HmnWorkertCE HmnWorkertByNtpID(int NtpID)
        {
            return _DbContext.HmnWorkertByNtpID(NtpID);
        }
        public HmnAdmonitionCE HmnWorkerCE_DetailByWkrID(int WkrID)
        {
            return _DbContext.HmnWorkerCE_DetailByWkrID(WkrID);
        }
        public HmnAdmonitionCE HmnWorkerCE_DetailByNtpID(int NtpID)
        {
            return _DbContext.HmnWorkerCE_DetailByNtpID(NtpID);
        }

        public string BankAccountCorrelative()
        {
            return _DbContext.BankAccountCorrelative();
        }
        public bool HmnBiometricEquipment_HmnBiometricEquipmentByIP(string ip, int UsrConnect, bool isConnect)
        {
            return _DbContext.HmnBiometricEquipment_HmnBiometricEquipmentByIP(ip, UsrConnect, isConnect);
        }

        #endregion

        #region HmnWorkerAllowance
        public DataTableAdapter HmnWorkerAllowanceByPagination(DataTableRequest dtr)
        {
            return _DbContext.HmnWorkerAllowanceByPagination(dtr);
        }
        public HmnWorkerAllowanceCE HmnWorkerAllowanceCERecord(HmnWorkerAllowanceCE obj)
        {
            return _DbContext.HmnWorkerAllowanceCERecord(obj);
        }
        public DataTable HmnWorkerAllowanceReportReceive(HmnWorkerAllowanceCE obj)
        {
            return _DbContext.HmnWorkerAllowanceReportReceive(obj);
        }
        public HmnWorkerAllowanceCE HmnWorkerAllowanceCE_Document(string PrsDocumentNumber, int UsrID, string Date, byte TypeIncident)
        {
            return _DbContext.HmnWorkerAllowanceCE_Document(PrsDocumentNumber, UsrID, Date, TypeIncident);
        }
        #endregion

        #region HmnHouseholdAllowance

        public DataTableAdapter HmnHouseholdAllowanceByPagination(DataTableRequest dtr, int parameter)
        {
            return _DbContext.HmnHouseholdAllowanceByPagination(dtr, parameter);
        }
        public HmnHouseHoldAllowanceCE HmnHouseHoldAllowanceCERecord(HmnHouseHoldAllowanceCE obj)
        {
            return _DbContext.HmnHouseHoldAllowanceCERecord(obj);
        }
        public DataTable HmnHouseholdAllowanceReportReceive(HmnHouseholdAllowance obj)
        {
            return _DbContext.HmnHouseholdAllowanceReportReceive(obj);
        }
        public DataTable HmnHouseholdAllowanceReport18Years(HmnHouseholdAllowance obj)
        {
            return _DbContext.HmnHouseholdAllowanceReport18Years(obj);
        }
        public DataTable HmnHouseHoldAllowanceReport_Only18Years()
        {
            return _DbContext.HmnHouseHoldAllowanceReport_Only18Years();
        }
        public DataTable HmnHouseholdAllowanceReportChild(HmnHouseholdAllowance obj)
        {
            return _DbContext.HmnHouseholdAllowanceReportChild(obj);
        }
        #endregion

        #region HmnHouseHoldAllowanceDetail
        public DataTableAdapter HmnHouseHoldAllowanceDetailByPagination(DataTableRequest dt, HmnHouseHoldAllowanceDetailCE had)
        {
            return _DbContext.HmnHouseHoldAllowanceDetailByPagination(dt, had);
        }
        #endregion

        #region HouseHoldAllowanceDocument
        public DataTableAdapter HmnHouseholdAllowanceDocumentByPagination(DataTableRequest dtr)
        {
            return _DbContext.HmnHouseholdAllowanceDocumentByPagination(dtr);
        }
        #endregion

        #region HmnAccessScheduling
        public DataTableAdapter HmnAccessSchedulingPagination(DataTableRequest dt, HmnAccessSchedulingCE filter)
        {
            return _DbContext.HmnAccessSchedulingPagination(dt, filter);
        }
        public DataTable HmnAccessSchedulingReport(DataTableRequest dt, HmnAccessSchedulingCE filter)
        {
            return _DbContext.HmnAccessSchedulingReport(dt, filter);
        }
        #endregion

        #region HmnJournalEntry
        public DataTableAdapter HmnJournalEntryCEByPagination(DataTableRequest dt, HmnJournalEntryCE obj)
        {
            return _DbContext.HmnJournalEntryCEByPagination(dt, obj);
        }
        public HmnJournalEntryCE HmnJournalEntryCERecord(HmnJournalEntryCE obj)
        {
            return _DbContext.HmnJournalEntryCERecord(obj);
        }
        public List<HmnJournalEntryCE> HmnJournalEntryCEListLoad()
        {
            return _DbContext.HmnJournalEntryCEListLoad();
        }
        public void HmnJournalEntryCEUpdate(HmnJournalEntryCE obj)
        {
            _DbContext.HmnJournalEntryCEUpdate(obj);
        }
        #endregion

        #region CARD
        public DataTableAdapter HmnCardByPagination(DataTableRequest dt, HmnCardCE obj)
        {

            return _DbContext.HmnCardByPagination(dt, obj);
        }

        public DataTableAdapter HmnAccessProfitPayment_P(DataTableRequest dt)
        {
            return _DbContext.HmnAccessProfitPayment_P(dt);
        }
        #endregion

        #region HmnAccessRestriction
        public DataTableAdapter HmnAccessRestriction_P(DataTableRequest dt)
        {
            return _DbContext.HmnAccessRestriction_P(dt);
        }
        #endregion

        #region HmnVaccine
        public DataTableAdapter HmnVaccineByPagination(DataTableRequest dtr, HmnVaccineCE obj)
        {
            return _DbContext.HmnVaccineByPagination(dtr, obj);
        }
        public HmnVaccineCE HmnVaccineCERecord(HmnVaccineCE obj)
        {
            return _DbContext.HmnVaccineCERecord(obj);
        }
        public HmnVaccineCE HmnVaccineCE_Vaccine(HmnVaccineCE obj)
        {
            return _DbContext.HmnVaccineCE_Vaccine(obj);
        }
        public DataTable HmnVaccineReportReceive()
        {
            return _DbContext.HmnVaccineReportReceive();
        }
        #endregion


        #region PreRegisterPerson
        public DataTableAdapter HmnPreRegisterPerson_P(DataTableRequest obj)
        {
            return _DbContext.HmnPreRegisterPerson_P(obj);
        }
        #endregion

        #region AssignBusPerson
        public DataTableAdapter HmnAssignBusPerson_P(DataTableRequest dt)
        {
            return _DbContext.HmnAssignBusPerson_P(dt);
        }
        public List<HmnAssignBusPersonCE> HmnAssignBusPerson_ExportToExcel(HmnAssignBusPerson obj)
        {
            return _DbContext.HmnAssignBusPerson_ExportToExcel(obj);
        }
        #endregion


        #region HmnReasonForLivelihood
        public DataTableAdapter HmnReasonForLivelihood_P(DataTableRequest dt)
        {
            return _DbContext.HmnReasonForLivelihood_P(dt);
        }

        public List<HmnReasonForLivelihoodCE> HmnReasonForLivelihood_L(byte typeAdmonition)
        {
            return _DbContext.HmnReasonForLivelihood_L(typeAdmonition);
        }

        #endregion
        #region gang
        public DataTableAdapter HmnGang_P(DataTableRequest dt)
        {
            return _DbContext.HmnGang_P(dt);
        }
        public List<Hmnquadrille> HmnGang_List(HmnquadrilleFilter obj)
        {
            return _DbContext.HmnGang_List(obj);
        }
        #endregion


        #region Validar si hay un turno activo
        public HmnBusTurnCE HmnBusTurn_Active(HmnBusTurnCE obj)
        {
            return _DbContext.HmnBusTurn_Active(obj);
        }
        #endregion


        #region Obtener cuantas personas van subiendo
        public HmnBusTurnCE HmnEntryPersonBus_QuantityByTurnActive(HmnBusTurnCE obj)
        {
            return _DbContext.HmnEntryPersonBus_QuantityByTurnActive(obj);
        }
        #endregion

        #region Contrato
        public DataTableAdapter HmnAgreement_P(DataTableRequest dt)
        {
            return _DbContext.HmnAgreement_P(dt);
        }
        public HmnWorkertCE HmnworkerPersonCE_ByWkrID(int WkrID, int AgtID)
        {
            return _DbContext.HmnworkerPersonCE_ByWkrID(WkrID, AgtID);
        }
        public List<HmnPositionCE> HmnPosition_List(HmnPositionFilter obj)
        {
            return _DbContext.HmnPosition_List(obj);
        }
        public HmnAgreementCE HmnContractByWkrID(int WkrID)
        {
            return _DbContext.HmnContractByWkrID(WkrID);
        }
        public List<HmnWorkerFingerprintTemp> HmnWorkerFingerprintTemp_L(string document)
        {
            return _DbContext.HmnWorkerFingerprintTemp_L(document);
        }
        public List<HmnWorkerFingerprint> HmnWorkerFingerprint_List(int NtpID)
        {
            return _DbContext.HmnWorkerFingerprint_List(NtpID);
        }
        public List<HmnAgreementCE> HmnAgreement_PI(int AgtID)
        {
            return _DbContext.HmnAgreement_PI(AgtID);
        }
        public HmnUserIPConfig HmnUserIPConfig_L(int UsrID)
        {
            return _DbContext.HmnUserIPConfig_L(UsrID);
        }

        #endregion

        #region HmnHoliday

        public DataTableAdapter HmnHoliday_P(DataTableRequest dt)
        {
            return _DbContext.HmnHoliday_P(dt);
        }
        public DataTable HmnHoliday_assign(DataTable wkrIDs, DateTime date, decimal hoursQuantity, int requestID)
        {
            return _DbContext.HmnHoliday_assign(wkrIDs, date, hoursQuantity, requestID);
        }
        #endregion

        #region HmnBiometricEquipment
        #region Paginacion
        public DataTableAdapter HmnBiometricEquipment_P(DataTableRequest dt)
        {
            return _DbContext.HmnBiometricEquipment_P(dt);
        }
        #endregion

        #region Listar
        public List<HmnBiometricEquipment> HmnBiometricEquipment_L()
        {
            return _DbContext.HmnBiometricEquipment_L();
        }
        #endregion
        #region Listar biometricos por trabajador
        public List<HmnBiometricEquipment> HmnBiometricEquipment_BiometricForWkr(int WkrID)
        {
            return _DbContext.HmnBiometricEquipment_BiometricForWkr(WkrID);
        }
        #endregion

        #region
        public HmnBiometricEquipment HmnBiometricEquipment_UrsConnect(int usrConnect)
        {
            return _DbContext.HmnBiometricEquipment_UrsConnect(usrConnect);
        }
        #endregion
        #endregion

        #region EducationalLevel
        public List<HmnEducationalLevel> HmnEducationalLevel_L()
        {
            return _DbContext.HmnEducationalLevel_L();
        }
        public DataTableAdapter HmnEducationalLevel_P(DataTableRequest dtr)
        {
            return _DbContext.HmnEducationalLevel_P(dtr);
        }
        #endregion
        #region HmnConfigSegurityEquipment
        public DataTableAdapter HmnConfigSegurityEquipment_P(DataTableRequest dtr)
        {
            return _DbContext.HmnConfigSegurityEquipment_P(dtr);
        }
        public List<HmnConfigSegurityEquipment> HmnConfigSegurityEquipment_L(HmnConfigSegurityEquipment obj)
        {
            return _DbContext.HmnConfigSegurityEquipment_L(obj);
        }
        #endregion


        #region Vacations
        public List<HmnVacationsListCE> HmnVacations_L(string textSearch, byte isAdmin, int NtpID, int PstID)
        {
            return _DbContext.HmnVacations_L(textSearch, isAdmin, NtpID, PstID);
        }
        public List<HmnVacationsDetailExcelCE> HmnVacations_LSD(int? PstBossID, DateTime? VcdBeginDate, DateTime? VcdEndDate)
        {
            return _DbContext.HmnVacations_LSD(PstBossID, VcdBeginDate, VcdEndDate);
        }
        public List<HmnVacationsExcelCE> HmnVacations_LS(HmnVacationsReportFilter filter)
        {
            return _DbContext.HmnVacations_LS(filter);
        }
        public List<HmnVacationsListEventCE> HmnVacations_LE(DateTime firstFormattedDate, DateTime lastFormattedDate, int isAdmin, int PstID)
        {
            return _DbContext.HmnVacations_LE(firstFormattedDate, lastFormattedDate, isAdmin, PstID);
        }
        public DataTableAdapter HmnVacations_P(DataTableRequest dtr)
        {
            return _DbContext.HmnVacations_P(dtr);
        }
        public List<HmnHistoryWorkerCE> HmnHistoryWorker_P(HmnHistoryWorkerFilter obj)
        {
            return _DbContext.HmnHistoryWorker_P(obj);
        }
        public DataTable HmnVacationsReportManagement_P(HmnVacationsReportManagementFilter obj)
        {
            return _DbContext.HmnVacationsReportManagement_P(obj);
        }
        public DataTableAdapter HmnVacationsDetail_P(DataTableRequest dtr)
        {
            return _DbContext.HmnVacationsDetail_P(dtr);
        }
        public List<HmnVacationsControlCE> HmnVacationsControl_P(HmnVacationsControlFilter dtr)
        {
            return _DbContext.HmnVacationsControl_P(dtr);
        }
        public DataTableAdapter HmnVacationsPrograming_P(DataTableRequest dtr)
        {
            return _DbContext.HmnVacationsPrograming_P(dtr);
        }
        public HmnVacationsProgramingApproved HmnVacationsProgramingApproved_S(HmnVacationsProgramingApproved dtr)
        {
            return _DbContext.HmnVacationsProgramingApproved_S(dtr);
        }
        public HmnVacationsProgramingApprovedDetail HmnVacationsProgramingApprovedDetail_S(HmnVacationsProgramingApprovedDetail dtr)
        {
            return _DbContext.HmnVacationsProgramingApprovedDetail_S(dtr);
        }
        #endregion

        #region HmnBiometricWorker
        #region Paginacion
        public DataTableAdapter HmnBiometricWorker_P(DataTableRequest dtr)
        {
            return _DbContext.HmnBiometricWorker_P(dtr);
        }
        #endregion
        #region Listar trabajadores por biometrico
        public List<HmnBiometricWorkerCE> HmnBiometricWorker_listWorkersByBiometric(int dt)
        {
            return _DbContext.HmnBiometricWorker_listWorkersByBiometric(dt);
        }
        #endregion
        #region Check si existe trabajador en biometrico
        public bool HmnBiometricWorker_CheckBiometricWorkerExists(int WkrID, int BieID)
        {
            return _DbContext.HmnBiometricWorker_CheckBiometricWorkerExists(WkrID, BieID);
        }
        #endregion
        #endregion
        #region HmnChangeShiftMass
        public DataTableAdapter HmnChangeShiftMass_P(DataTableRequest dt)
        {
            return _DbContext.HmnChangeShiftMass_P(dt);
        }
        public HmnChangeShiftMassCE HmnChangeShiftMass_S(HmnChangeShiftMassCE dt)
        {
            return _DbContext.HmnChangeShiftMass_S(dt);
        }
        #endregion

        #region Marking
        public DataTableAdapter HmnMarking_P(DataTableRequest dtr)
        {
            return _DbContext.HmnMarking_P(dtr);
        }

        #region Marking - Duplicar registro
        public HmnMarking HmnMarking_Duplicate(HmnMarking obj)
        {
            return _DbContext.HmnMarking_Duplicate(obj);
        }
        #endregion
        public bool HmnMarking_insertMarkingFromBiometric(int workerID, System.DateTime date, string ipAddress)
        {
            return _DbContext.HmnMarking_insertMarkingFromBiometric(workerID, date, ipAddress);
        }
        #endregion

        #region Generate Txt
        public List<HmnGenerateTxtCE> HmnGenerateTxt_L(HmnGenerateTxtCE filter)
        {
            return _DbContext.HmnGenerateTxt_L(filter);
        }
        #endregion
        #region HmnGenerateTxt - Reporte Excel
        public DataTable HmnGenerateTxt_R(DataTableRequest dt)
        {
            return _DbContext.HmnGenerateTxt_R(dt);
        }
        #endregion
        #region HmnSchedules
        public DataTableAdapter HmnSchedules_P(DataTableRequest dtr)
        {
            return _DbContext.HmnSchedules_P(dtr);
        }
        public List<HmnSchedules> HmnSchedules_L()
        {
            return _DbContext.HmnSchedules_L();
        }
        public List<HmnScheduleDetailCE> HmnSchedules_getDetailsByID(int SdsID)
        {
            return _DbContext.HmnSchedules_getDetailsByID(SdsID);
        }

        public bool HmnSchedules_deleteDetailByID(int SddID, int requestID)
        {
            return _DbContext.HmnSchedules_deleteDetailByID(SddID, requestID);
        }
        #endregion

        public List<HmnRecruitmentCall> HmnRecruitmentCall_L()
        {
            return _DbContext.HmnRecruitmentCall_L();
        }
        #region HmnScheduleWorker
        public DataTableAdapter HmnScheduleWorker_P(DataTableRequest obj)
        {
            return _DbContext.HmnScheduleWorker_P(obj);
        }
        public List<HmnScheduleWorker> HmnScheduleWorker_L()
        {
            return _DbContext.HmnScheduleWorker_L();
        }
        #endregion

        public DataTableAdapter HmnCasualtyList_P(DataTableRequest dt)
        {
            return _DbContext.HmnCasualtyList_P(dt);
        }

        public DataTableAdapter HmnAgreement_PR(DataTableRequest dt)
        {
            return _DbContext.HmnAgreement_PR(dt);
        }

        public List<HmnContractReportUnloadExcelCE> HmnAgreement_LR(HmnContractReportFilter obj)
        {
            return _DbContext.HmnAgreement_LR(obj);
        }

        #region HmnReportAriStart
        public List<HmnReportAriStartCE> HmnReportAriStart_L(HmnReportAriStartFilter obj)
        {
            return _DbContext.HmnReportAriStart_L(obj);
        }
        public List<HmnDigitalConsentAriCE> HmnDigitalConsentAri_L(HmnDigitalConsentAriFilter obj)
        {
            return _DbContext.HmnDigitalConsentAri_L(obj);
        }
        public HmnQRGeneratorCE HmnQRGenerator_L(HmnQRGeneratorFilter obj)
        {
            return _DbContext.HmnQRGenerator_L(obj);
        }
        #endregion

        #region HmnPersonnelNotSubjects
        public DataTableAdapter HmnPersonnelNotSubjects_P(DataTableRequest dt)
        {
            return _DbContext.HmnPersonnelNotSubjects_P(dt);
        }

        public List<HmnPersonnelNotSubjects> HmnPersonnelNotSubjects_L()
        {
            return _DbContext.HmnPersonnelNotSubjects_L();
        }
        #endregion

        #region WorkerTab
        public List<HmnWorkerTabCE> HmnWokerTab_List(int PrsID)
        {
            return _DbContext.HmnWokerTab_List(PrsID);
        }
        #endregion

        #region HmnAgreementMovemt_Edit
        public bool HmnAgreementMovemt_Edit(HmnAgreementMovemts obj)
        {
            return _DbContext.HmnAgreementMovemt_Edit(obj);
        }
        #endregion
        #region HmnCreationPeriods
        public DataTableAdapter HmnCreationPeriods_P(DataTableRequest dt)
        {
            return _DbContext.HmnCreationPeriods_P(dt);
        }

        public List<HmnCreationPeriods> HmnCreationPeriods_L(byte type, int? year)
        {
            return _DbContext.HmnCreationPeriods_L(type, year);
        }
        #endregion

        #region HmnHoursReport
        public DataTableAdapter HmnHoursReport_P(DataTableRequest dt)
        {
            return _DbContext.HmnHoursReport_P(dt);
        }

        public List<HmnHoursReportCE> HmnHoursReport_L(HmnHoursReportFilter filter)
        {
            return _DbContext.HmnHoursReport_L(filter);
        }

        public List<HmnHoursReportExcelCE> HmnHoursReport_LD(string HrtDocument, DateTime? HrtBeginDate, DateTime? HrtEndDate)
        {
            return _DbContext.HmnHoursReport_LD(HrtDocument, HrtBeginDate, HrtEndDate);
        }
        #endregion

        #region HmnAttendanceRemote
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_List(HmnRemoteWorkCE obj)
        {
            return _DbContext.HmnAttendanceRemote_List(obj);
        }
        #endregion

        #region HmnScheduleWorkerDetail
        public DataTableAdapter HmnScheduleWorkerDetail_P(DataTableRequest dtr)
        {
            return _DbContext.HmnScheduleWorkerDetail_P(dtr);
        }
        public List<HmnScheduleWorkerDetailCE> HmnScheduleWorkerDetail_L(int SdwID)
        {
            return _DbContext.HmnScheduleWorkerDetail_L(SdwID);
        }
        #endregion

        #region HmnDangerSST
        public DataTableAdapter HmnDangerSST_P(DataTableRequest dtr)
        {
            return _DbContext.HmnDangerSST_P(dtr);
        }
        public DataTableAdapter HmnDangerSSTDetail_P(DataTableRequest dtr)
        {
            return _DbContext.HmnDangerSSTDetail_P(dtr);
        }
        public DataTableAdapter HmnDangerSSTRecommendation_P(DataTableRequest dtr)
        {
            return _DbContext.HmnDangerSSTRecommendation_P(dtr);
        }
        public HmnDangerSSTDataCE HmnDangerSST_L(HmnDangerSSTDataCE obj)
        {
            return _DbContext.HmnDangerSST_L(obj);
        }
        public HmnDangerSST HmnDangerSST_Duplicate(HmnDangerSST obj)
        {
            return _DbContext.HmnDangerSST_Duplicate(obj);
        }
        #endregion
        #region HmnRemoteWork
        public DataTableAdapter HmnRemoteWork_P(DataTableRequest dtr)
        {
            return _DbContext.HmnRemoteWork_P(dtr);
        }
        public List<HmnRemoteWork> HmnRemoteWork_L()
        {
            return _DbContext.HmnRemoteWork_L();
        }
        #endregion

        #region HmnMassiveAssistanceGang
        public DataTableAdapter HmnMassiveAssistanceGang_P(DataTableRequest dt)
        {
            return _DbContext.HmnMassiveAssistanceGang_P(dt);
        }

        public List<HmnMassiveAssistanceGangCE> HmnMassiveAssistanceGang_L(HmnMassiveAssistanceGangCE obj)
        {
            return _DbContext.HmnMassiveAssistanceGang_L(obj);
        }
        #endregion

        #region HmnRemoteTasks
        public DataTableAdapter HmnRemoteTasks_P(DataTableRequest dt)
        {
            return _DbContext.HmnRemoteTasks_P(dt);
        }
        public List<HmnRemoteTasksCE> HmnRemoteTasks_L(HmnRemoteTasksCE obj)
        {
            return _DbContext.HmnRemoteTasks_L(obj);
        }
        #endregion

        #region Control  de Distribucion
        public DataTableAdapter HmnDistributionControl_P(DataTableRequest dt)
        {
            return _DbContext.HmnDistributionControl_P(dt);
        }
        public List<HmnWorketActiveCE> HmnDistributionControl_L(HmnDistributionControlFilter dt)
        {
            return _DbContext.HmnDistributionControl_L(dt);
        }
        #endregion
        #region Control  de Distribucion Trabajador
        public DataTableAdapter HmnDistributionControlWorker_P(DataTableRequest dt)
        {
            return _DbContext.HmnDistributionControlWorker_P(dt);
        }

        #endregion

        public int HmnJournalGetSerie(string yyMM)
        {
            return _DbContext.HmnJournalGetSerie(yyMM);
        }

        public HmnScheduleWorkerDetailCE HmnWorkerCE_ScheduleByWkrID(int WkrID)
        {
            return _DbContext.HmnWorkerCE_ScheduleByWkrID(WkrID);
        }
        public DataTableAdapter HmnAttendanceRemote_P(DataTableRequest dt)
        {
            return _DbContext.HmnAttendanceRemote_P(dt);
        }
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_ListValidation(HmnRemoteWorkCE obj)
        {
            return _DbContext.HmnAttendanceRemote_ListValidation(obj);
        }
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_ListApproval(HmnRemoteWorkCE obj)
        {
            return _DbContext.HmnAttendanceRemote_ListApproval(obj);
        }
        public List<HmnAttendanceRemoteCE> HmnAttendanceRemote_ListMarking(HmnAttendanceRemoteCE obj)
        {
            return _DbContext.HmnAttendanceRemote_ListMarking(obj);
        }
        public SecOption HmnWorkerAllowanceCE_VerificationOption(SecOption obj, int requestID)
        {
            return _DbContext.HmnWorkerAllowanceCE_VerificationOption(obj, requestID);
        }
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_SeeValidations(HmnRemoteWorkCE obj)
        {
            return _DbContext.HmnAttendanceRemote_SeeValidations(obj);
        }
        public DataTableAdapter HmnHoursWorked_P(DataTableRequest dtr)
        {
            return _DbContext.HmnHoursWorked_P(dtr);
        }
        public bool HmnHoursWorked_updateCache(int WkrID, DateTime StarTime, DateTime EndDate, int requestID)
        {
            return _DbContext.HmnHoursWorked_updateCache(WkrID, StarTime, EndDate, requestID);
        }
        public List<HmnMarkingCE> HmnMarking_GetMarkingByWorkerAndDate(int WkrID, DateTime StarTime, DateTime EndDate)
        {
            return _DbContext.HmnMarking_GetMarkingByWorkerAndDate(WkrID, StarTime, EndDate);
        }
        public bool HmnHoursWorked_CreateReconsideration(HmnScheduleCacheDetailConsideration rc, int requestID)
        {
            return _DbContext.HmnHoursWorked_CreateReconsideration(rc, requestID);
        }
        public bool HmnHoursWorked_RevertReconsideration(ReconsiderationHistory rc, int UsrID)
        {
            return _DbContext.HmnHoursWorked_RevertReconsideration(rc, UsrID);
        }
        public List<ReconsiderationHistory> HmnHoursWorked_ReconsiderationHistory(long cacheDetailID)
        {
            return _DbContext.HmnHoursWorked_ReconsiderationHistory(cacheDetailID);
        }
        public DataTable HmnAttendance_GenerateDistributionReport(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            return _DbContext.HmnAttendance_GenerateDistributionReport(HmnHoursWorkedFilter, UsrID);
        }
        public DataTable HmnAttendance_GenerateDistributionExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            return _DbContext.HmnAttendance_GenerateDistributionExcel(HmnHoursWorkedFilter, UsrID);
        }
        public DataTable HoursWorked_ReportExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter)
        {
            return _DbContext.HoursWorked_ReportExcel(HmnHoursWorkedFilter);
        }
        public DataTable HmnAttendance_ValidateConsolidated(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID)
        {
            return _DbContext.HmnAttendance_ValidateConsolidated(hmnHoursWorkedFilter, UsrID);
        }
        public bool HmnAttendance_SyncDay(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID)
        {
            return _DbContext.HmnAttendance_SyncDay(hmnHoursWorkedFilter, UsrID);
        }
        public DataTableAdapter HmnHoursWorked_ConsolidateReportP(DataTableRequest dtr)
        {
            return _DbContext.HmnHoursWorked_ConsolidateReportP(dtr);
        }
        public DataTable HmnHoursWorked_ShowDistribution(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            return _DbContext.HmnHoursWorked_ShowDistribution(HmnHoursWorkedFilter, UsrID);
        }
        public DataTable HmnHoursWorked_ShowHourBankPreview(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            return _DbContext.HmnHoursWorked_ShowHourBankPreview(HmnHoursWorkedFilter, UsrID);
        }
        public bool HmnHoursWorked_updateStatusPayd(HmnScheduleCache obj, int requestID)
        {
            return _DbContext.HmnHoursWorked_updateStatusPayd(obj, requestID);
        }
        public bool HmnHoursWorked_ChangeStatusRest(HmnScheduleCache obj, int requestID)
        {
            return _DbContext.HmnHoursWorked_ChangeStatusRest(obj, requestID);
        }
        public DataTable HmnHoursWorked_L(HmnHoursWorkedFilter filter)
        {
            return _DbContext.HmnHoursWorked_L(filter);
        }
        public DataTable HmnHoursWorked_ListDaily(HmnHoursWorkedFilter filter)
        {
            return _DbContext.HmnHoursWorked_ListDaily(filter);
        }
        public DataTable HmnHoursWorked_ListMarkingWorker(HmnHoursWorkedFilter filter)
        {
            return _DbContext.HmnHoursWorked_ListMarkingWorker(filter);
        }
        public List<HmnMarkingCE> HmnMarking_VerificationMarking(HmnMarkingFilter obj)
        {
            return _DbContext.HmnMarking_VerificationMarking(obj);
        }
        public DataTable HmnMarking_CalculateStatus(HmnMarkingFilter filter)
        {
            return _DbContext.HmnMarking_CalculateStatus(filter);
        }
        public DataTable HmnMarking_DialingQuery(HmnMarkingFilter filter)
        {
            return _DbContext.HmnMarking_DialingQuery(filter);
        }
        public DataTable HmnMarking_ListTimeTabMarking(int WkrID, string MrkMarking)
        {
            return _DbContext.HmnMarking_ListTimeTabMarking(WkrID, MrkMarking);
        }
        public DataRow HmnMarking_SearchVacationByWorker(int WkrID, string MrkMarking)
        {
            return _DbContext.HmnMarking_SearchVacationByWorker(WkrID, MrkMarking);
        }
        public DataTable HmnMarking_ScheduleDate(int WkrID, string MrkMarking)
        {
            return _DbContext.HmnMarking_ScheduleDate(WkrID, MrkMarking);
        }

        public bool HmnMarking_ExistState(int WkrID, DateTime iniInterval, DateTime endInterval, string MrkStatus, byte? MrkIncidence, byte? mode, int MrkID, DateTime MrkDateTime)
        {
            return _DbContext.HmnMarking_ExistState(WkrID, iniInterval, endInterval, MrkStatus, MrkIncidence, mode, MrkID, MrkDateTime);
        }

        public DataTable HmnMarking_statusLastMarking(int WkrID, string MrkMarking, string MrkTime, string TSQL)
        {
            return _DbContext.HmnMarking_statusLastMarking(WkrID, MrkMarking, MrkTime, TSQL);
        }

        public DataTable HmnMarking_WorkerShedule(int WshID)
        {
            return _DbContext.HmnMarking_WorkerShedule(WshID);
        }

        public DataTable HmnMarking_HNGetShiftByDayOff(DateTime DateTimeMark, int ScheduleID, string MrkIncidence, int ScheduleWkrID, byte? MrkRange)
        {
            return _DbContext.HmnMarking_HNGetShiftByDayOff(DateTimeMark, ScheduleID, MrkIncidence, ScheduleWkrID, MrkRange);
        }

        public string HmnMarking_statusMarking(int WkrID, int? numMark)
        {
            return _DbContext.HmnMarking_statusMarking(WkrID, numMark);
        }

        public DataTable HmnMarking_GetShiftByDay(DateTime DateTimeMark, int codShedule, string MrkIncidence, int codSheduleWorker, byte? range)
        {
            return _DbContext.HmnMarking_GetShiftByDay(DateTimeMark, codShedule, MrkIncidence, codSheduleWorker, range);
        }

        public DataTable HmnMarking_searchMissingJustifiedWorker(int WkrID, string MrkMarking, short PermissionID)
        {
            return _DbContext.HmnMarking_searchMissingJustifiedWorker(WkrID, MrkMarking, PermissionID);
        }

        public DataTable HmnMarking_SearchPermissionMarking(int WkrID, DateTime dtOfficialEntry, DateTime dtOfficialEnd)
        {
            return _DbContext.HmnMarking_SearchPermissionMarking(WkrID, dtOfficialEntry, dtOfficialEnd);
        }

        public DataTable HmnMarking_StatusLastP(int WkrID, DateTime dtDateTimeMark)
        {
            return _DbContext.HmnMarking_StatusLastP(WkrID, dtDateTimeMark);
        }

        public int HmnMarking_EndPermisoIntervaloSecond(int WkrID, DateTime dtOfficialEntry, DateTime dtOfficialEnd, string TmpSQL)
        {
            return _DbContext.HmnMarking_EndPermisoIntervaloSecond(WkrID, dtOfficialEntry, dtOfficialEnd, TmpSQL);
        }

        public DataTable HmnMarking_HolidayNL(string date)
        {
            return _DbContext.HmnMarking_HolidayNL(date);
        }

        public DataTable HmnMarking_DayHoliday(string month, string day, string year)
        {
            return _DbContext.HmnMarking_DayHoliday(month, day, year);
        }

        public DataRow HmnMarking_statusHL(int WkrID, string date, string time, string tmpSql)
        {
            return _DbContext.HmnMarking_statusHL(WkrID, date, time, tmpSql);
        }

        public HmnMarkingCE HmnMarking_Update(HmnMarkingCE obj)
        {
            return _DbContext.HmnMarking_Update(obj);
        }
        public HmnMarkingCE HmnMarking_I(HmnMarkingInsertCE obj)
        {
            return _DbContext.HmnMarking_I(obj);
        }
        public HmnAdmonitionCE HmnAdmonition_changeStatus(HmnAdmonitionCE obj)
        {
            return _DbContext.HmnAdmonition_changeStatus(obj);
        }

        #region HmnPaymentSlideConfirmed
        public HmnPaymentSlipResultCE HmnPaymentSlipConfirmed_P(DataTableRequest dt)
        {
            return _DbContext.HmnPaymentSlipConfirmed_P(dt);
        }
        public List<HmnPaymentSlipListCE> HmnPaymentsConfirmed_L(HmnPaymentSlideConfirmedFilter flt)
        {
            return _DbContext.HmnPaymentsConfirmed_L(flt);
        }

        public List<HmnTypeDocumentPaymentSlip> HmnTypeDocumentPaymentSlip_L()
        {
            return _DbContext.HmnTypeDocumentPaymentSlip_L();
        }
        #endregion

        #region HmnOccupationalGroup
        public DataTableAdapter HmnOccupationalGroup_P(DataTableRequest dt)
        {
            return _DbContext.HmnOccupationalGroup_P(dt);
        }
        public List<HmnOccupationalGroupCE> HmnOccupationalGroup_L()
        {
            return _DbContext.HmnOccupationalGroup_L();
        }
        #endregion
        #region HmnHierarchicalLevel
        public DataTableAdapter HmnHierarchicalLevel_P(DataTableRequest dt)
        {
            return _DbContext.HmnHierarchicalLevel_P(dt);
        }
        public List<HmnHierarchicalLevelCE> HmnHierarchicalLevel_L()
        {
            return _DbContext.HmnHierarchicalLevel_L();
        }
        #endregion

        public DataTableAdapter HmnPreviousContract_P(DataTableRequest obj)
        {
            return _DbContext.HmnPreviousContract_P(obj);
        }
    }
}
