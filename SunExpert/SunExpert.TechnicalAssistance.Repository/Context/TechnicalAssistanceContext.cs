using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Repository.Configuration;
using SunExpert.TechnicalAssistance.Repository.Configuration.Visit;
using System.Data.Entity;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext : ContextDbContext
    {
        #region Constructor
        static TechnicalAssistanceContext()
        {
            Database.SetInitializer<TechnicalAssistanceContext>(null);
        }
        internal TechnicalAssistanceContext() : base() { }
        internal TechnicalAssistanceContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Entity


        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Configurations.Add(new TasCertificationsConfiguration());
            modelBuilder.Configurations.Add(new TasAgriculturalFarmConfiguration());
            modelBuilder.Configurations.Add(new TasProducerConfiguration());
            modelBuilder.Configurations.Add(new TasProducerBankConfiguration());
            modelBuilder.Configurations.Add(new TasAssistementDriverVehicleConfiguration());
            modelBuilder.Configurations.Add(new TasHarvestScheduleConfiguration());
            modelBuilder.Configurations.Add(new TasHarvestScheduleForemanConfiguration());
            modelBuilder.Configurations.Add(new TasTransportConfiguration());
            modelBuilder.Configurations.Add(new TasHarvestScheduleMaterialConfiguration());

            modelBuilder.Configurations.Add(new TasFarmLotConfiguration());
            modelBuilder.Configurations.Add(new TasAsignmentSuperviceForemaConfiguration());
            modelBuilder.Configurations.Add(new TasAsignmentSuperviceForemanDetailConfiguration());
            modelBuilder.Configurations.Add(new TasAsignmentCultiveMaterialConfiguration());
            modelBuilder.Configurations.Add(new TasVarietyConfiguration());
            modelBuilder.Configurations.Add(new TasSubZoneConfiguration());
            modelBuilder.Configurations.Add(new TasZonConfiguration());

            modelBuilder.Configurations.Add(new TasCommitmentCarrierMaterialConfiguration());
            modelBuilder.Configurations.Add(new TasConfigurationPriseConfiguration());
            modelBuilder.Configurations.Add(new TasPaymentCategoryConfiguration());
            modelBuilder.Configurations.Add(new TasPaymentCategoryDetailConfiguration());
            modelBuilder.Configurations.Add(new TasListSuppliesConfiguration());
            modelBuilder.Configurations.Add(new TasListSupplieDetailConfiguration());
            modelBuilder.Configurations.Add(new TasArticleTypeVisitaConfiguration());
            modelBuilder.Configurations.Add(new TasTechnicalVisitConfiguration());
            modelBuilder.Configurations.Add(new TasInputOutputMaterialConfiguration());
            modelBuilder.Configurations.Add(new TasInputOutputMaterialDetailConfiguration());
            modelBuilder.Configurations.Add(new TasCertificationScheduleConfiguration());
            modelBuilder.Configurations.Add(new TasCertificationProducerConfiguration());

            //modelBuilder.Configurations.Add(new TasCrewsAssistanceConfiguration());
            modelBuilder.Configurations.Add(new TasTransportZonKmConfiguration());
            modelBuilder.Configurations.Add(new TasTransportPriceConfiguration());
            //modelBuilder.Configurations.Add(new TasTransportPriceDetailConfiguration());

            modelBuilder.Configurations.Add(new TasConfigurationVehicleConfiguration());
            modelBuilder.Configurations.Add(new TasPlagueConfiguration());
            modelBuilder.Configurations.Add(new TasPlagueCultiveConfiguration());
            modelBuilder.Configurations.Add(new TasCertificationProducerRequirementConfiguration());
            modelBuilder.Configurations.Add(new TasWarehouseConfiguration());
            modelBuilder.Configurations.Add(new TasWarehouseEntranceConfiguration());
            modelBuilder.Configurations.Add(new TasWarehouseEntranceDetailConfiguration());

            modelBuilder.Configurations.Add(new TasTransportPaymentConfiguration());
            modelBuilder.Configurations.Add(new TasTransportPaymentDetailConfiguration());
            modelBuilder.Configurations.Add(new TasTransportCosteConfiguration());

            modelBuilder.Configurations.Add(new TasProgrammingStorageConfiguration());
            modelBuilder.Configurations.Add(new TasProgrammingStorageDetailConfiguration());

            modelBuilder.Configurations.Add(new TasReceptionStorageConfiguration());
            modelBuilder.Configurations.Add(new TasReceptionStorageDetailConfiguration());
            modelBuilder.Configurations.Add(new TasReceptionSurveillanceConfiguration());
            modelBuilder.Configurations.Add(new TasReceptionSurveillanceGangConfiguration());
            modelBuilder.Configurations.Add(new TasReceptionSurveillanceTransportConfiguration());


            modelBuilder.Configurations.Add(new TasVisitArticleConfiguration());
            modelBuilder.Configurations.Add(new TasMarginPriceConfiguration());
            modelBuilder.Configurations.Add(new TasSectorConfiguration());
            modelBuilder.Configurations.Add(new TasSubSectorConfiguration());
            modelBuilder.Configurations.Add(new TasHarvestMaterialConfiguration());
            modelBuilder.Configurations.Add(new TasAgriculturalFarmResponsibleCollectingConfiguration());
            modelBuilder.Configurations.Add(new TasAgriculturalFarmResponsibleSupervisorConfiguration());
            modelBuilder.Configurations.Add(new TasTransportParametersConfiguration());

            modelBuilder.Configurations.Add(new TasAssignLicenseVehicleConfiguration());
            modelBuilder.Configurations.Add(new TasTypeCertificationConfiguration());
            modelBuilder.Configurations.Add(new TasTypeCertificationDetailConfiguration());

            modelBuilder.Configurations.Add(new TasGroupZonConfiguration());
            modelBuilder.Configurations.Add(new TasTransportPaymentAditionalConfiguration());

            modelBuilder.Configurations.Add(new TasConfigurationPriceGroupConfiguration());
            modelBuilder.Configurations.Add(new TasConfigurationPriceGroupDetailConfiguration());

            #region VISITAS
            modelBuilder.Configurations.Add(new TasVisitActivityCulturalConfiguration());
            modelBuilder.Configurations.Add(new TasVisitConfiguration());
            modelBuilder.Configurations.Add(new TasVisitInstallationEvaluationConfiguration());
            modelBuilder.Configurations.Add(new TasVisitPerformedActivitiesConfiguration());
            modelBuilder.Configurations.Add(new TasVisitPerformedApplicationConfiguration());
            modelBuilder.Configurations.Add(new TasVisitPhytosanitaryEvaluationConfiguration());
            modelBuilder.Configurations.Add(new TasVisitProductApplicationConfiguration());
            modelBuilder.Configurations.Add(new TasVisitRecomendationConfiguration());
            modelBuilder.Configurations.Add(new TasVisitRecomendationHeadConfiguration());
            modelBuilder.Configurations.Add(new TasVisitStagePhenologicalConfiguration());
            modelBuilder.Configurations.Add(new TasVisitRecomendationObsConfiguration());
            #endregion

            modelBuilder.Configurations.Add(new TasTruckTransportCostConfiguration());
            modelBuilder.Configurations.Add(new TasTransferTruckConfiguration());
            modelBuilder.Configurations.Add(new TasScheduledPaymentsConfiguration());
            modelBuilder.Configurations.Add(new TasScheduledPaymentsDataConfiguration());

            modelBuilder.Configurations.Add(new TasProgrammingStorageMaquilaConfiguration());
            modelBuilder.Configurations.Add(new TasProgrammingStorageMaquilaDetailConfiguration());
            modelBuilder.Configurations.Add(new TasProgrammingStorageMaquila_SaveDirectConfiguration());
            modelBuilder.Configurations.Add(new TasRawMaterialAnalysisConfiguration());
            modelBuilder.Configurations.Add(new TasRawMaterialAnalysisDetailConfiguration());
            modelBuilder.Configurations.Add(new TasProjectionsConfiguration());
            modelBuilder.Configurations.Add(new TasFarmLotPhoneConfiguration());
            modelBuilder.Configurations.Add(new TasFarmLotPlantsConfiguration());
            modelBuilder.Configurations.Add(new TasWeeklyProjectionConfiguration());
            modelBuilder.Configurations.Add(new TasVisitsToProducersConfiguration());
            modelBuilder.Configurations.Add(new TasNegotiationCompaniesConfiguration());
            modelBuilder.Configurations.Add(new TasSunshineAdvantagesConfiguration());
            modelBuilder.Configurations.Add(new TasOpportunitiesForImprovementConfiguration());
            modelBuilder.Configurations.Add(new TasProducerContractConfiguration());

            #region Leyner
            modelBuilder.Configurations.Add(new TasParamTypeMaterialConfiguration());
            modelBuilder.Configurations.Add(new TasReceptionTransferConfiguration());
            modelBuilder.Configurations.Add(new TasConfigurationPriceTransportConfiguration());
            modelBuilder.Configurations.Add(new TasTransportPriceRateConfiguration());
            modelBuilder.Configurations.Add(new TasTransportPaymentRecordConfiguration());
            #endregion

            #region TasAdvanceProducer_TasAdvanceProducerDetail
            modelBuilder.Configurations.Add(new TasAdvanceProducerConfiguration());
            modelBuilder.Configurations.Add(new TasAdvanceProducerDetailConfiguration());
            modelBuilder.Configurations.Add(new TasAdvanceProducerAttachmentConfiguration());
            modelBuilder.Configurations.Add(new TasAdvanceProducerFarmLotConfiguration());

            #endregion
            // Alerts
            modelBuilder.Configurations.Add(new TasAlertDefinitionConfiguration());
            modelBuilder.Conventions.Add(new FunctionsConvention<TechnicalAssistanceContext>("dbo"));

            modelBuilder.Configurations.Add(new TasDocumentSignatureConfiguration());

        }
        #endregion
    }
}
