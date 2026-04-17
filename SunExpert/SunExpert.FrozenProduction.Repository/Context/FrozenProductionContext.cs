using CodeFirstStoreFunctions;
using Sunexpert.FrozenProduction.Repository.Configuration;
using SunExpert.Framework.DataContext;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Repository.Configuration;
using System.Data.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext : ContextDbContext
    {
        #region Constructor
        static FrozenProductionContext()
        {
            Database.SetInitializer<FrozenProductionContext>(null);
        }
        internal FrozenProductionContext() : base() { }
        internal FrozenProductionContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Configurations.Add(new PrfBrixConfiguration());


            modelBuilder.Conventions.Add(new FunctionsConvention<FrozenProductionContext>("dbo"));
            modelBuilder.Configurations.Add(new FrzTunnelMadurationConfiguration());
            modelBuilder.Configurations.Add(new FrzZoomSelectionConfiguration());
            modelBuilder.Configurations.Add(new FrzLotProductionSelectionPalletConfiguration());
            modelBuilder.Configurations.Add(new FrzMaturationTunnelPalletConfiguration());
            modelBuilder.Configurations.Add(new FrzCoolingChamberConfiguration());
            modelBuilder.Configurations.Add(new FrzSamplingLocationConfiguration());
            modelBuilder.Configurations.Add(new FrzDisinfectedPalletConfiguration());
            modelBuilder.Configurations.Add(new FrzFruitStateConfiguration());

            // reception congelado 
            modelBuilder.Configurations.Add(new FrzfrozenSamplingConfiguration());
            modelBuilder.Configurations.Add(new FrzBrixFrozenConfiguration());
            modelBuilder.Configurations.Add(new FrzColorFrozenConfiguration());
            modelBuilder.Configurations.Add(new FrzDamageFrozenConfiguration());
            modelBuilder.Configurations.Add(new FrzMaturityFrozenConfiguration());
            modelBuilder.Configurations.Add(new FrzSizeFrozenConfiguration());

            modelBuilder.Configurations.Add(new FrzPhFrozenConfiguration());
            modelBuilder.Configurations.Add(new FrzFirmnessFrozenConfiguration());
            modelBuilder.Configurations.Add(new FrzTasteFrozenConfiguration());

            modelBuilder.Configurations.Add(new FrzMaturationTunnelPalletReEntryConfiguration());


            // procesos 
            modelBuilder.Configurations.Add(new FrzProcessRegistrationConfiguration());
            modelBuilder.Configurations.Add(new FrzProcessRegistrationDetailConfiguration());
            modelBuilder.Configurations.Add(new FrzDiscardReceptionProcessConfiguration());


            modelBuilder.Configurations.Add(new FrzBoardingChamberConfiguration());


            modelBuilder.Configurations.Add(new FrzExportPalletConfiguration());
            modelBuilder.Configurations.Add(new FrzExportPalletDetailConfigutation());
            modelBuilder.Configurations.Add(new FrzMaturationChamberEntryPalletConfiguration());


            modelBuilder.Configurations.Add(new FrzMatureBalancePalletConfiguration());
            modelBuilder.Configurations.Add(new FrzMaturationStateConfiguration());
            modelBuilder.Configurations.Add(new FrzPalletProcessConfiguration());

            modelBuilder.Configurations.Add(new FrzMaturationAmbientConfiguration());
            modelBuilder.Configurations.Add(new FrzCalifornianConfiguration());
            modelBuilder.Configurations.Add(new FrzCategoryStateFruitConfiguration());




            modelBuilder.Configurations.Add(new FrzMaturationCalifornianEntryPalletConfiguration());
            modelBuilder.Configurations.Add(new FrzMaturationEnvironmentEntryPalletConfiguration());

            modelBuilder.Configurations.Add(new FrzDamageFlawCultiveConfiguration());

            modelBuilder.Configurations.Add(new FrzColorByCultiveConfiguration());
            modelBuilder.Configurations.Add(new FrzDiscardDefectCultiveConfiguration());
            modelBuilder.Configurations.Add(new FrzLotProductionSelectionPalletDefectConfiguration());
            modelBuilder.Configurations.Add(new FrzTreatmentConfiguration());

            modelBuilder.Configurations.Add(new FrzDisinfectedSelectionConfiguration());
            modelBuilder.Configurations.Add(new FrzDamageJabaConfiguration());

            modelBuilder.Configurations.Add(new FrzSamplingLocationSelectionConfiguration());
            modelBuilder.Configurations.Add(new FrzWashSelectionConfiguration());

            modelBuilder.Configurations.Add(new FrzAcidityFrozenConfiguration());
            modelBuilder.Configurations.Add(new FrzReceptionFrozenUploadSapConfiguration());

            modelBuilder.Configurations.Add(new FrzTechnicalspecificationsByCultiveConfiguration());
            modelBuilder.Configurations.Add(new FrzConfigTunnelStatusConfiguration());

            modelBuilder.Configurations.Add(new FrzTemperatureHoursEthyleneConfiguration());

            modelBuilder.Configurations.Add(new FrzCustomersMaturationConfiguration());
            modelBuilder.Configurations.Add(new FrzCreateTableConfiguration());
            modelBuilder.Configurations.Add(new FrzProductionGroupConfiguration());

            modelBuilder.Configurations.Add(new FrzProductionGroupDetailConfiguration());

            modelBuilder.Configurations.Add(new FrzProductionCategoryConfiguration());

            modelBuilder.Configurations.Add(new FrzDollProccessConfiguration());
            modelBuilder.Configurations.Add(new FrzDollProccessDetailConfiguration());


            modelBuilder.Configurations.Add(new FrzProductionLineConfiguration());
            modelBuilder.Configurations.Add(new FrzTypeExitCategoryConfiguration());
            modelBuilder.Configurations.Add(new FrzCtnLinesProcessConfiguration());
            modelBuilder.Configurations.Add(new FrzCtnDetailLinesProcessConfiguration());

            modelBuilder.Configurations.Add(new FrzCtnPermissionsPersonByGroupConfiguration());
            modelBuilder.Configurations.Add(new FrzDollTableConfiguration());
            modelBuilder.Configurations.Add(new FrzCtnLinesProcessStopConfiguration());

            modelBuilder.Configurations.Add(new FrzAssemblyStaticConfiguration());
            modelBuilder.Configurations.Add(new FrzWeightBagStaticConfiguration());
            modelBuilder.Configurations.Add(new FrzCtnLinesProcessCutConfiguration());

            modelBuilder.Configurations.Add(new FrzCtnProcessContainersConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingLinesConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingGroupConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingGroupDetailConfiguration());


            modelBuilder.Configurations.Add(new FrzAssemblyBigBoxConfiguration());
            modelBuilder.Configurations.Add(new FrzAssemblyBigBoxDetailConfiguration());

            modelBuilder.Configurations.Add(new FrzLinesPackingOutConfiguration());
            modelBuilder.Configurations.Add(new FrzLinesPackingViewsConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingLinesGroupConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingLinesOutProcessConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingLinesProcessPauseConfiguration());


            modelBuilder.Configurations.Add(new FrzAssingBingToLineOutProcessConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingArmedPalletConfiguration());
            modelBuilder.Configurations.Add(new FrzConditioningRoleConfiguration());

            modelBuilder.Configurations.Add(new FrzChamberDispatchTunnelsConfiguration());
            modelBuilder.Configurations.Add(new FrzChamberIncomePalletConfiguration());
            modelBuilder.Configurations.Add(new FrzchamberdispatchtunnelsLevelConfiguration());


            modelBuilder.Configurations.Add(new FrzProcessSamplingConfiguration());
            modelBuilder.Configurations.Add(new FrzProcessSamplingDetailConfiguration());
            modelBuilder.Configurations.Add(new FrzCtnPalletsDiscartLotConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingWorkStationConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingWorkStationProcessConfiguration());


            modelBuilder.Configurations.Add(new FrzPackingAssistanceWorkStationConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingAssingBingToTableConfiguration());

            modelBuilder.Configurations.Add(new FrzCtnLinesProcessResponsibleDetailConfiguration());
            modelBuilder.Configurations.Add(new FrzCtnMangosHoursConfiguration());

            modelBuilder.Configurations.Add(new FrzCtnAddDefectsProcessConfiguration());

            modelBuilder.Configurations.Add(new FrzCtnSendKgLinesProcessConfiguration());


            modelBuilder.Configurations.Add(new FrzPackingLinesInProcessConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingAssistanceLineInProcessConfiguration());

            modelBuilder.Configurations.Add(new FrzCtnResponsibleStopConfiguration());
            modelBuilder.Configurations.Add(new FrzCtnResponsibleStopDetailConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingLineInPeriodsConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingLinesProcessResponsibleConfiguration());
            modelBuilder.Configurations.Add(new FrzIncomePalletChamberAreaConfiguration());
            modelBuilder.Configurations.Add(new FrzIncomePalletObservedChamberConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingAssistanceLineOutProcessConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingSealersBagConfiguration());

            modelBuilder.Configurations.Add(new PackingSealersBagProcessConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingSealedBagsConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingArmedBoxConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingArmedBoxDetailConfiguration());

            modelBuilder.Configurations.Add(new FrzPackingArmedPalletDetailConfiguration());
            modelBuilder.Configurations.Add(new FrzChamberPrePackingConfiguration());

            modelBuilder.Configurations.Add(new FrzChamberPrePackingDetailConfiguration());

            modelBuilder.Configurations.Add(new FrzChamberPickingConfiguration());

            modelBuilder.Configurations.Add(new FrzChamberPickingDetailConfiguration());
            modelBuilder.Configurations.Add(new FrzChamberPrePackingDispatchConfiguration());

            modelBuilder.Configurations.Add(new FrzChamberDispatchTunnelsChamberConfiguration());
            modelBuilder.Configurations.Add(new FrzChamberDispatchTunnelsDetailsConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingWorkStationRolesConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingWorkStationRolesDetailConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingResponsibleLinesConfiguration());
            modelBuilder.Configurations.Add(new FrzChamberReEntryConfiguration());

            modelBuilder.Configurations.Add(new FrzPrePackingTypesCultiveConfiguration());
            modelBuilder.Configurations.Add(new FrzPrePackingTypesCutConfiguration());
            modelBuilder.Configurations.Add(new FrzPrePackingTypesPackingConfiguration());


            modelBuilder.Configurations.Add(new FrzChamberCustomerBrandConfiguration());
            modelBuilder.Configurations.Add(new FrzChamberCustomerBrandDetailConfiguration());
            modelBuilder.Configurations.Add(new FrzChamberIncomePalletDetailConfiguration());
            modelBuilder.Configurations.Add(new FrzTypeStateFinalConfiguration());
            modelBuilder.Configurations.Add(new FrzChamberPrePackingCustomersConfiguration());
            modelBuilder.Configurations.Add(new FrzMaturationDateTimeConfiguration());
            modelBuilder.Configurations.Add(new FrzTypeCutPackingConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingLossConfiguration());

            modelBuilder.Configurations.Add(new FrzObservationsPackingConfiguration());
            modelBuilder.Configurations.Add(new FrzSubGroupConfiguration());
            modelBuilder.Configurations.Add(new FrzSelectionGreenConfiguration());
            modelBuilder.Configurations.Add(new FrzSelectionGreenPalletConfiguration());
            modelBuilder.Configurations.Add(new FrzCtnLinesProcessConfigHourCondRoleConfiguration());
            modelBuilder.Configurations.Add(new FrzConfigurationFrozenConfiguration());
            modelBuilder.Configurations.Add(new FrzReceptionFrozenCaliberUploadSapConfiguration());
            modelBuilder.Configurations.Add(new FrzDefectsProcessConfiguration());
            modelBuilder.Configurations.Add(new FrzProcessSamplingDefectsConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingImportPalletConfiguration());
            modelBuilder.Configurations.Add(new FrzPackingImportPalletDetailConfiguration());


        }

        #endregion
    }
}
