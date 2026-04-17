using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Data;
namespace SunExpert.HumanResource.RepositoryInterface.Repository
{
    public partial interface IHumanResourceRepository : IRepositoryDev
    {
        List<HmnOrganizationLevelCE> HmnOrganizationLevel(HmnOrganizationLevelCE parent);
        List<HmnContractList> HmnContractList_List(string PrsDocumentNumber);
        List<HmnContractListCE> HmnContractList_ListData(HmnContractListCE filter);
        List<HmnContractListCE> HmnContractList_ListConstant(HmnContractListCE filter);
        List<HmnContractListCertificated> HmnContractList_ListCertificated(int AgcID);
        List<HmnContractListDataCE> HmnContractList_validateGroup(string contractIds, byte TypeLaborDocument);
        DataTableAdapter HmnOrganizationNoLevel(DataTableRequest dtr);
        HmnOrganizationLevelCE PositionsOrganizationGraphic(HmnOrganizationLevelCE obj);

        #region HmnAdmonition
        DataTableAdapter HmnAdmonitionByPagination(DataTableRequest dtr, HmnAdmonitionCE obj);
        HmnAdmonitionCE HmnAdminitionByNtpID(int NtpID);
        HmnAdmonitionCE HmnAdmonitionCERecord(HmnAdmonitionCE obj);
        HmnAdmonitionCE HmnAdmonitionCE_Admonition(HmnAdmonitionCE obj);
        DataTable HmnAdmonitionReportReceive(HmnAdmonitionCE obj);
        #endregion
        List<HmnRecruitmentCall> HmnRecruitmentCall_L();
        #region HmnAdmonitionDocument
        DataTableAdapter HmnAdmonitionDocumentCEByAdmonitionPagination(DataTableRequest dtr);
        #endregion

        #region Worker
        List<HmnWorkerCE> HmnWorkerCEByList(string workername, byte typepayroll);
        List<HmnWorkerCE> HmnWorkerCEBirthdayTodayMail(HmnWorkerCE obj);
        List<string> HmnWorkerCE_BirthdayEmailsToPstID(int PstID, int WkrID);
        DataTable HmnWorkerCEEmployeeBirthday(HmnWorkerCE obj);
        DataTableAdapter HmnWorkerByPagination(DataTableRequest dtr);
        HmnWorkertCE HmnWorkertByNtpID(int NtpID);
        HmnAdmonitionCE HmnWorkerCE_DetailByWkrID(int WkrID);
        HmnAdmonitionCE HmnWorkerCE_DetailByNtpID(int NtpID);

        string BankAccountCorrelative();
        bool HmnBiometricEquipment_HmnBiometricEquipmentByIP(string ip, int UsrConnect, bool isConnect);
        #endregion

        #region HmnWorkerAllowance
        DataTableAdapter HmnWorkerAllowanceByPagination(DataTableRequest dtr);
        HmnWorkerAllowanceCE HmnWorkerAllowanceCERecord(HmnWorkerAllowanceCE obj);
        DataTable HmnWorkerAllowanceReportReceive(HmnWorkerAllowanceCE obj);

        HmnWorkerAllowanceCE HmnWorkerAllowanceCE_Document(string PrsDocumentNumber, int UsrID, string Date, byte TypeIncident);

        #endregion

        #region HmnHouseholdAllowance
        DataTableAdapter HmnHouseholdAllowanceByPagination(DataTableRequest dtr, int parameter);
        DataTable HmnHouseholdAllowanceReportReceive(HmnHouseholdAllowance obj);
        DataTable HmnHouseholdAllowanceReport18Years(HmnHouseholdAllowance obj);
        DataTable HmnHouseHoldAllowanceReport_Only18Years();
        DataTable HmnHouseholdAllowanceReportChild(HmnHouseholdAllowance obj);
        HmnHouseHoldAllowanceCE HmnHouseHoldAllowanceCERecord(HmnHouseHoldAllowanceCE obj);
        #endregion

        #region HmnHouseHoldAllowanceDetail
        DataTableAdapter HmnHouseHoldAllowanceDetailByPagination(DataTableRequest dt, HmnHouseHoldAllowanceDetailCE had);


        #endregion
        #region HmnHouseHoldAllowanceDocument
        DataTableAdapter HmnHouseholdAllowanceDocumentByPagination(DataTableRequest dt);
        #endregion

        #region HmnAccessScheduling
        DataTableAdapter HmnAccessSchedulingPagination(DataTableRequest dt, HmnAccessSchedulingCE filter);
        DataTable HmnAccessSchedulingReport(DataTableRequest dt, HmnAccessSchedulingCE obj);
        #endregion

        #region HmnJournalEntry
        DataTableAdapter HmnJournalEntryCEByPagination(DataTableRequest dt, HmnJournalEntryCE obj);
        HmnJournalEntryCE HmnJournalEntryCERecord(HmnJournalEntryCE obj);
        List<HmnJournalEntryCE> HmnJournalEntryCEListLoad();
        void HmnJournalEntryCEUpdate(HmnJournalEntryCE obj);
        #endregion

        #region CARD
        DataTableAdapter HmnCardByPagination(DataTableRequest dt, HmnCardCE obj);
        #endregion

        #region HmnAccessProfitPayment
        DataTableAdapter HmnAccessProfitPayment_P(DataTableRequest dt);
        #endregion

        #region HmnAccesRestriction
        DataTableAdapter HmnAccessRestriction_P(DataTableRequest dt);
        #endregion

        #region HmnVaccine
        DataTableAdapter HmnVaccineByPagination(DataTableRequest dtr, HmnVaccineCE obj);
        HmnVaccineCE HmnVaccineCERecord(HmnVaccineCE obj);
        HmnVaccineCE HmnVaccineCE_Vaccine(HmnVaccineCE obj);
        DataTable HmnVaccineReportReceive();
        #endregion


        #region PreRegisterPerson
        DataTableAdapter HmnPreRegisterPerson_P(DataTableRequest obj);
        #endregion

        DataTableAdapter HmnAssignBusPerson_P(DataTableRequest dt);
        List<HmnAssignBusPersonCE> HmnAssignBusPerson_ExportToExcel(HmnAssignBusPerson dt);

        #region HmnReasonForLivelihood
        DataTableAdapter HmnReasonForLivelihood_P(DataTableRequest dt);

        List<HmnReasonForLivelihoodCE> HmnReasonForLivelihood_L(byte typeAdmonition);
        #endregion
        #region Gang
        DataTableAdapter HmnGang_P(DataTableRequest dt);

        List<Hmnquadrille> HmnGang_List(HmnquadrilleFilter obj);
        #endregion

        #region Validar si hay un turno activo
        HmnBusTurnCE HmnBusTurn_Active(HmnBusTurnCE obj);
        #endregion

        #region Obtener cuantas personas van subiendo
        HmnBusTurnCE HmnEntryPersonBus_QuantityByTurnActive(HmnBusTurnCE obj);
        #endregion

        #region Contrato
        DataTableAdapter HmnAgreement_P(DataTableRequest dt);
        HmnWorkertCE HmnworkerPersonCE_ByWkrID(int WkrID, int AgtID);
        List<HmnWorkerFingerprintTemp> HmnWorkerFingerprintTemp_L(string document);
        List<HmnWorkerFingerprint> HmnWorkerFingerprint_List(int NtpID);
        List<HmnAgreementCE> HmnAgreement_PI(int AgtID);
        List<HmnPositionCE> HmnPosition_List(HmnPositionFilter obj);
        HmnAgreementCE HmnContractByWkrID(int WkrID);
        HmnUserIPConfig HmnUserIPConfig_L(int UsrID);


        #endregion

        #region HmnHoliday
        DataTableAdapter HmnHoliday_P(DataTableRequest dtr);

        DataTable HmnHoliday_assign(DataTable WkrIDs, DateTime date, decimal HoursQuantity, int requestID);
        #endregion
        #region EducationalLevel
        List<HmnEducationalLevel> HmnEducationalLevel_L();
        DataTableAdapter HmnEducationalLevel_P(DataTableRequest dtr);
        #endregion

        #region Vacations
        List<HmnVacationsListCE> HmnVacations_L(string textSearch, byte isAdmin, int NtpID, int PstID);
        List<HmnVacationsDetailExcelCE> HmnVacations_LSD(int? PstBossID, DateTime? VcdBeginDate, DateTime? VcdEndDate);
        List<HmnVacationsExcelCE> HmnVacations_LS(HmnVacationsReportFilter filter);
        List<HmnVacationsListEventCE> HmnVacations_LE(DateTime firstFormattedDate, DateTime lastFormattedDate, int isAdmin, int PstID);
        DataTableAdapter HmnVacations_P(DataTableRequest dtr);
        List<HmnHistoryWorkerCE> HmnHistoryWorker_P(HmnHistoryWorkerFilter obj);
        DataTable HmnVacationsReportManagement_P(HmnVacationsReportManagementFilter obj);
        DataTableAdapter HmnVacationsDetail_P(DataTableRequest dtr);
        List<HmnVacationsControlCE> HmnVacationsControl_P(HmnVacationsControlFilter dtr);
        DataTableAdapter HmnVacationsPrograming_P(DataTableRequest dtr);
        HmnVacationsProgramingApproved HmnVacationsProgramingApproved_S(HmnVacationsProgramingApproved dtr);
        HmnVacationsProgramingApprovedDetail HmnVacationsProgramingApprovedDetail_S(HmnVacationsProgramingApprovedDetail dtr);
        #endregion

        #region HmnBiometricEquipment
        #region Paginacion
        DataTableAdapter HmnBiometricEquipment_P(DataTableRequest dt);
        #endregion

        #region Listar
        List<HmnBiometricEquipment> HmnBiometricEquipment_L();
        List<HmnBiometricEquipment> HmnBiometricEquipment_BiometricForWkr(int w);
        #endregion

        #region UrsConnect
        HmnBiometricEquipment HmnBiometricEquipment_UrsConnect(int usrConnect);
        #endregion
        #endregion

        //HmnBiometricWorker
        #region HmnBiometricWorker
        #region Paginacion
        DataTableAdapter HmnBiometricWorker_P(DataTableRequest dt);
        #endregion
        #region Listar trabajadores por biometrico
        List<HmnBiometricWorkerCE> HmnBiometricWorker_listWorkersByBiometric(int BieID);
        #endregion

        #region Listar huellas trabajadores por biometrico
        List<HmnBiometricWorkerFingerPrintCE> HmnBiometricWorkerFingerPrint_L(int NtpID);
        #endregion

        #region HmnBiometricWorker_ChangeStatusBiometricWorker
        bool HmnBiometricWorker_ChangeStatusBiometricWorker(int WkrID, int BieID, int UsrUpdate);
        #endregion

        #region Check si existe trabajador por biometrico
        bool HmnBiometricWorker_CheckBiometricWorkerExists(int WkrID, int BieID);
        #endregion
        #endregion

        #region HmnChangeShiftMass
        DataTableAdapter HmnChangeShiftMass_P(DataTableRequest dt);
        HmnChangeShiftMassCE HmnChangeShiftMass_S(HmnChangeShiftMassCE obj);
        #endregion

        #region HmnConfigSegurityEquipment
        DataTableAdapter HmnConfigSegurityEquipment_P(DataTableRequest dtr);

        List<HmnConfigSegurityEquipment> HmnConfigSegurityEquipment_L(HmnConfigSegurityEquipment obj);
        #endregion

        #region Marking
        DataTableAdapter HmnMarking_P(DataTableRequest dtr);
        #endregion

        #region Programming Storage - Duplicar registro
        HmnMarking HmnMarking_Duplicate(HmnMarking obj);
        bool HmnMarking_insertMarkingFromBiometric(int workerID, DateTime date, string ipAddress);
        #endregion


        #region Generate Txt
        List<HmnGenerateTxtCE> HmnGenerateTxt_L(HmnGenerateTxtCE filter);
        #endregion

        #region  HmnGenerateTxt - Reporte
        DataTable HmnGenerateTxt_R(DataTableRequest dr);
        #endregion

        #region HmnSchedules
        DataTableAdapter HmnSchedules_P(DataTableRequest dt);
        List<HmnSchedules> HmnSchedules_L();
        List<HmnScheduleDetailCE> HmnSchedules_getDetailsByID(int SdsID);
        bool HmnSchedules_deleteDetailByID(int SdsID, int requestID);
        #endregion
        #region HmnScheduleWorker
        DataTableAdapter HmnScheduleWorker_P(DataTableRequest dtr);
        List<HmnScheduleWorker> HmnScheduleWorker_L();
        //List<HmnRecruitmentCall> HmnRecruitmentCall_L();
        #endregion

        DataTableAdapter HmnCasualtyList_P(DataTableRequest dt);
        DataTableAdapter HmnAgreement_PR(DataTableRequest dt);
        List<HmnContractReportUnloadExcelCE> HmnAgreement_LR(HmnContractReportFilter obj);

        #region HmnReportAriStart
        List<HmnReportAriStartCE> HmnReportAriStart_L(HmnReportAriStartFilter obj);
        List<HmnDigitalConsentAriCE> HmnDigitalConsentAri_L(HmnDigitalConsentAriFilter obj);
        HmnQRGeneratorCE HmnQRGenerator_L(HmnQRGeneratorFilter obj);
        #endregion

        #region HmnPersonnelNotSubjects
        DataTableAdapter HmnPersonnelNotSubjects_P(DataTableRequest dt);
        List<HmnPersonnelNotSubjects> HmnPersonnelNotSubjects_L();
        #endregion

        #region WorkerTab
        List<HmnWorkerTabCE> HmnWokerTab_List(int PrsID);
        bool HmnAgreementMovemt_Edit(HmnAgreementMovemts ntp);
        #endregion

        #region HmnCreationPeriods
        DataTableAdapter HmnCreationPeriods_P(DataTableRequest dt);
        List<HmnCreationPeriods> HmnCreationPeriods_L(byte type, int? year);
        #endregion

        #region HmnHoursReport
        DataTableAdapter HmnHoursReport_P(DataTableRequest dt);
        List<HmnHoursReportCE> HmnHoursReport_L(HmnHoursReportFilter filter);
        List<HmnHoursReportExcelCE> HmnHoursReport_LD(string HrtDocument, DateTime? HrtBeginDate, DateTime? HrtEndDate);
        #endregion

        #region HmnAttendanceRemote
        List<HmnRemoteWorkCE> HmnAttendanceRemote_List(HmnRemoteWorkCE obj);
        #endregion

        #region HmnScheduleWorkerDetail
        DataTableAdapter HmnScheduleWorkerDetail_P(DataTableRequest dtr);
        List<HmnScheduleWorkerDetailCE> HmnScheduleWorkerDetail_L(int SdwID);
        #endregion

        #region HmnDangerSST
        DataTableAdapter HmnDangerSST_P(DataTableRequest dtr);
        DataTableAdapter HmnDangerSSTDetail_P(DataTableRequest dtr);
        DataTableAdapter HmnDangerSSTRecommendation_P(DataTableRequest dtr);
        HmnDangerSSTDataCE HmnDangerSST_L(HmnDangerSSTDataCE obj);
        HmnDangerSST HmnDangerSST_Duplicate(HmnDangerSST obj);
        #endregion
        #region HmnRemoteWork
        DataTableAdapter HmnRemoteWork_P(DataTableRequest obj);
        List<HmnRemoteWork> HmnRemoteWork_L();
        #endregion

        #region HmnMassiveAssistanceGang
        DataTableAdapter HmnMassiveAssistanceGang_P(DataTableRequest dt);
        List<HmnMassiveAssistanceGangCE> HmnMassiveAssistanceGang_L(HmnMassiveAssistanceGangCE obj);
        #endregion

        #region HmnRemoteTasks
        DataTableAdapter HmnRemoteTasks_P(DataTableRequest dt);
        List<HmnRemoteTasksCE> HmnRemoteTasks_L(HmnRemoteTasksCE obj);
        #endregion

        #region Control  de Distribucion            
        DataTableAdapter HmnDistributionControl_P(DataTableRequest dt);

        List<HmnWorketActiveCE> HmnDistributionControl_L(HmnDistributionControlFilter dt);
        #endregion

        #region Control  de Distribucion Trabajador           
        DataTableAdapter HmnDistributionControlWorker_P(DataTableRequest dt);

        #endregion

        int HmnJournalGetSerie(string yyMM);

        HmnScheduleWorkerDetailCE HmnWorkerCE_ScheduleByWkrID(int WkrID);
        DataTableAdapter HmnAttendanceRemote_P(DataTableRequest dt);
        List<HmnRemoteWorkCE> HmnAttendanceRemote_ListValidation(HmnRemoteWorkCE obj);
        List<HmnRemoteWorkCE> HmnAttendanceRemote_ListApproval(HmnRemoteWorkCE obj);
        List<HmnAttendanceRemoteCE> HmnAttendanceRemote_ListMarking(HmnAttendanceRemoteCE obj);
        SecOption HmnWorkerAllowanceCE_VerificationOption(SecOption obj, int requestID);
        List<HmnRemoteWorkCE> HmnAttendanceRemote_SeeValidations(HmnRemoteWorkCE obj);
        DataTableAdapter HmnHoursWorked_P(DataTableRequest rq);
        bool HmnHoursWorked_updateCache(int WkrID, DateTime StarTime, DateTime EndDate, int requestID);
        List<HmnMarkingCE> HmnMarking_GetMarkingByWorkerAndDate(int WkrID, DateTime StarTime, DateTime EndDate);
        bool HmnHoursWorked_CreateReconsideration(HmnScheduleCacheDetailConsideration rc, int requestID);
        bool HmnHoursWorked_RevertReconsideration(ReconsiderationHistory rc, int requestID);
        List<ReconsiderationHistory> HmnHoursWorked_ReconsiderationHistory(long cacheDetailID);
        DataTable HmnAttendance_GenerateDistributionReport(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID);
        DataTable HmnAttendance_GenerateDistributionExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID);
        DataTable HoursWorked_ReportExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter);
        DataTable HmnAttendance_ValidateConsolidated(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID);
        bool HmnAttendance_SyncDay(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID);
        DataTableAdapter HmnHoursWorked_ConsolidateReportP(DataTableRequest dt);
        DataTable HmnHoursWorked_ShowDistribution(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID);
        DataTable HmnHoursWorked_ShowHourBankPreview(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID);
        bool HmnHoursWorked_updateStatusPayd(HmnScheduleCache cache, int requestID);
        bool HmnHoursWorked_ChangeStatusRest(HmnScheduleCache cache, int requestID);
        DataTable HmnHoursWorked_L(HmnHoursWorkedFilter filter);
        DataTable HmnHoursWorked_ListDaily(HmnHoursWorkedFilter filter);
        DataTable HmnHoursWorked_ListMarkingWorker(HmnHoursWorkedFilter filter);
        List<HmnMarkingCE> HmnMarking_VerificationMarking(HmnMarkingFilter obj);
        DataTable HmnMarking_CalculateStatus(HmnMarkingFilter filter);
        DataTable HmnMarking_DialingQuery(HmnMarkingFilter filter);
        DataTable HmnMarking_ListTimeTabMarking(int WkrID, string MrkMarking);
        DataRow HmnMarking_SearchVacationByWorker(int WkrID, string MrkMarking);
        DataTable HmnMarking_ScheduleDate(int WkrID, string MrkMarking); //FALTA --
        bool HmnMarking_ExistState(int WkrID, DateTime iniInterval, DateTime endInterval, string MrkStatus, byte? MrkIncidence, byte? mode, int MrkID, DateTime MrkDateTime); //FALTA --
        DataTable HmnMarking_statusLastMarking(int WkrID, string MrkMarking, string MrkTime, string TSQL); //FALTA --
        DataTable HmnMarking_WorkerShedule(int WshID); //FALTA --
        DataTable HmnMarking_HNGetShiftByDayOff(DateTime DateTimeMark, int ScheduleID, string MrkIncidence, int ScheduleWkrID, byte? MrkRange); //FALTA --
        string HmnMarking_statusMarking(int WkrID, int? numMark); //FALTA --
        DataTable HmnMarking_GetShiftByDay(DateTime DateTimeMark, int codShedule, string MrkIncidence, int codSheduleWorker, byte? range); //FALTA --
        DataTable HmnMarking_searchMissingJustifiedWorker(int WkrID, string MrkMarking, short PermissionID); //FALTA --
        DataTable HmnMarking_SearchPermissionMarking(int WkrID, DateTime dtOfficialEntry, DateTime dtOfficialEnd); //FALTA --
        DataTable HmnMarking_StatusLastP(int WkrID, DateTime dtDateTimeMark); //FALTA --
        int HmnMarking_EndPermisoIntervaloSecond(int WkrID, DateTime dtofficialEntry, DateTime dtOfficialEnd, string TmpSQL); //FALTA --
        DataTable HmnMarking_HolidayNL(string date); //FALTA --
        DataTable HmnMarking_DayHoliday(string month, string day, string year); //FALTA --
        DataRow HmnMarking_statusHL(int WkrID, string Date, string Time, string tmpSql); //FALTA 
        HmnMarkingCE HmnMarking_Update(HmnMarkingCE obj);
        HmnMarkingCE HmnMarking_I(HmnMarkingInsertCE obj);
        HmnAdmonitionCE HmnAdmonition_changeStatus(HmnAdmonitionCE obj);

        #region HmnPaymentSlideConfirmed
        HmnPaymentSlipResultCE HmnPaymentSlipConfirmed_P(DataTableRequest rq);
        List<HmnPaymentSlipListCE> HmnPaymentsConfirmed_L(HmnPaymentSlideConfirmedFilter flt);
        List<HmnTypeDocumentPaymentSlip> HmnTypeDocumentPaymentSlip_L();
        #endregion

        #region HmnOccupationalGroup
        DataTableAdapter HmnOccupationalGroup_P(DataTableRequest dt);
        List<HmnOccupationalGroupCE> HmnOccupationalGroup_L();
        #endregion

        #region HmnHierarchicalLevel
        DataTableAdapter HmnHierarchicalLevel_P(DataTableRequest dt);
        List<HmnHierarchicalLevelCE> HmnHierarchicalLevel_L();
        #endregion

        DataTableAdapter HmnPreviousContract_P(DataTableRequest dt);

    }
}
