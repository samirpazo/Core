
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Repository.Configuration;
using System.Data.Entity;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext : ContextDbContext
    {
        #region Constructor
        static HumanResourceContext()
        {
            Database.SetInitializer<HumanResourceContext>(null);
        }
        internal HumanResourceContext() : base() { }
        internal HumanResourceContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Entity
        public virtual DbSet<HmnAgreement> HmnAgreement { get; set; }
        public virtual DbSet<HmnAdmonition> HmnAdmonition { get; set; }
        public virtual DbSet<HmnAdmonitionDocument> HmnAdmonitionDocument { get; set; }
        public virtual DbSet<HmnWorkerAllowance> HmnWorkerAllowance { get; set; }
        public virtual DbSet<HmnMedicRest> HmnMedicRest { get; set; }
        public virtual DbSet<HmnHouseholdAllowance> HmnHouseholdAllowance { get; set; }
        public virtual DbSet<HmnHouseholdAllowanceDetail> HmnHouseholdAllowanceDetail { get; set; }
        public virtual DbSet<HmnHouseholdAllowanceDocument> HmnHouseholdAllowanceDocument { get; set; }
        #endregion        

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Configurations.Add(new HmnOrganizationLevelConfiguration());
            modelBuilder.Configurations.Add(new HmnAdmonitionConfiguration());
            modelBuilder.Configurations.Add(new HmnAdmonitionDocumentConfiguration());
            modelBuilder.Configurations.Add(new HmnWorkerAllowanceConfiguration());
            modelBuilder.Configurations.Add(new HmnMedicRestConfiguration());
            modelBuilder.Configurations.Add(new HmnHouseholdAllowanceDetailConfiguration());
            modelBuilder.Configurations.Add(new HmnHouseholdAllowanceConfiguration());
            modelBuilder.Configurations.Add(new HmnAccessSchedulingConfiguration());
            modelBuilder.Configurations.Add(new HmnHouseholdAllowanceDocumentConfiguration());
            modelBuilder.Configurations.Add(new HmnCardConfiguration());
            modelBuilder.Configurations.Add(new HmnGangConfiguration());
            modelBuilder.Configurations.Add(new HmnAccesProfitPaymentConfiguration());
            modelBuilder.Configurations.Add(new HmnAccessRestrictionConfiguration());
            modelBuilder.Configurations.Add(new HmnVaccineConfiguration());
            modelBuilder.Configurations.Add(new HmnVaccineMassiveConfiguration());
            modelBuilder.Configurations.Add(new HmnPreRegisterPersonConfiguration());
            modelBuilder.Configurations.Add(new HmnAssignBusPersonConfiguration());
            modelBuilder.Configurations.Add(new HmnReasonForLivelihoodConfiguration());
            modelBuilder.Configurations.Add(new HmnBusTurnConfiguration());
            modelBuilder.Configurations.Add(new HmnEntryPersonBusConfiguration());
            modelBuilder.Configurations.Add(new HmnHolidayConfiguration());
            modelBuilder.Configurations.Add(new HmnBiometricEquipmentConfiguration());
            modelBuilder.Configurations.Add(new HmnEducationalLevelConfiguration());
            modelBuilder.Configurations.Add(new HmnVacationsConfiguration());
            modelBuilder.Configurations.Add(new HmnWorkertConfiguration());
            modelBuilder.Configurations.Add(new HmnAgreementConfiguration());
            modelBuilder.Configurations.Add(new HmnAgreementMovemtsConfiguration());
            modelBuilder.Configurations.Add(new HmnHealthConfiguration());
            modelBuilder.Configurations.Add(new HmnPensionConfiguration());
            modelBuilder.Configurations.Add(new HmnBankAccountConfiguration());
            modelBuilder.Configurations.Add(new HmnBiometricWorkerConfiguration());
            modelBuilder.Configurations.Add(new HmnConfigSegurityEquipmentConfiguration());
            modelBuilder.Configurations.Add(new HmnWorkerFingerprintConfiguration());
            modelBuilder.Configurations.Add(new HmnWorkerFingerprintTempConfiguration());
            modelBuilder.Configurations.Add(new HmnMarkingConfiguration());
            modelBuilder.Configurations.Add(new HmnContractListDataConfiguration());
            modelBuilder.Configurations.Add(new HmnSchedulesDetailConfiguration());
            modelBuilder.Configurations.Add(new HmnSchedulesConfiguration());
            modelBuilder.Configurations.Add(new HmnUserIPConfigConfiguration());
            modelBuilder.Configurations.Add(new HmnContractListDataDetailConfiguration());
            modelBuilder.Configurations.Add(new HmnScheduleWorkerConfiguration());
            modelBuilder.Configurations.Add(new HmnPersonnelNotSubjectsConfiguration());
            modelBuilder.Configurations.Add(new HmnContractPrintedConfiguration());
            modelBuilder.Configurations.Add(new HmnCreationPeriodsConfiguration());
            modelBuilder.Configurations.Add(new HmnAttendanceRemoteConfiguration());
            modelBuilder.Configurations.Add(new HmnHoursReportConfiguration());
            modelBuilder.Configurations.Add(new HmnDangerSSTConfiguration());
            modelBuilder.Configurations.Add(new HmnDangerSSTDetailConfiguration());
            modelBuilder.Configurations.Add(new HmnDangerSSTRecommendationConfiguration());
            modelBuilder.Configurations.Add(new HmnScheduleWorkerDetailConfiguration());
            modelBuilder.Configurations.Add(new HmnRemoteWorkConfiguration());
            modelBuilder.Configurations.Add(new HmnVacationsDetailConfiguration());
            modelBuilder.Configurations.Add(new HmnRemoteTasksConfiguration());
            modelBuilder.Configurations.Add(new HmnVacationsProgramingConfiguration());
            modelBuilder.Configurations.Add(new HmnDistributionControlConfiguration());
            modelBuilder.Configurations.Add(new HmnDistributionControlWorkerConfiguration());
            modelBuilder.Configurations.Add(new HmnHoursWorkedConfiguration());
            modelBuilder.Configurations.Add(new HmnVacationsControlConfiguration());
            modelBuilder.Configurations.Add(new HmnOccupationalGroupConfiguration());
            modelBuilder.Configurations.Add(new HmnHierarchicalLevelConfiguration());
            modelBuilder.Configurations.Add(new HmnPreviousContractConfiguration());
            modelBuilder.Configurations.Add(new HmnStaffingRequirementConfiguration());
            modelBuilder.Configurations.Add(new HmnWeeklyProjectionConfiguration());
            modelBuilder.Configurations.Add(new HmnRequirementApprovalConfiguration());
            modelBuilder.Configurations.Add(new HmnRecruitmentProcessConfiguration());
            modelBuilder.Configurations.Add(new HmnMassiveRecruitmentConfiguration());
            modelBuilder.Configurations.Add(new HmnCandidateProcessConfiguration());
            modelBuilder.Configurations.Add(new HmnCandidateStageHistoryConfiguration());
            modelBuilder.Configurations.Add(new HmnCandidateInterviewResponseConfiguration());
            modelBuilder.Configurations.Add(new HmnPublicRecruitmentConfiguration());
            modelBuilder.Configurations.Add(new HmnPublicRecruitmentContactEventConfiguration());

            modelBuilder.Conventions.Add(new FunctionsConvention<HumanResourceContext>("dbo"));

        }
        #endregion
    }
}
