using System.Data.Entity;
using CodeFirstStoreFunctions;
using Sunexpert.FreshProduction.Repository.Configuration;
using Sunexpert.FreshProduction.Repository.Configuration.Maintenance;
using Sunexpert.FreshProduction.Repository.Configuration.PrfSamplesDamage;
using SunExpert.Framework.DataContext;

namespace Sunexpert.FreshProduction.Repository
{

    public partial class FreshProductionContext : ContextDbContext
    {
        #region Constructor
        static FreshProductionContext()
        {
            Database.SetInitializer<FreshProductionContext>(null);
        }
        internal FreshProductionContext() : base() { }
        internal FreshProductionContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Entity


        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new PrfBrixConfiguration());
            modelBuilder.Configurations.Add(new PrfBrixDetailConfiguration());
            modelBuilder.Configurations.Add(new PrfBrixColorDetailConfiguration());


            modelBuilder.Configurations.Add(new PrfAlertHistoryConfiguration());
            modelBuilder.Configurations.Add(new PrfCreateLayetteConfiguration());

            modelBuilder.Configurations.Add(new PrfAlbaranConfiguration());
            //modelBuilder.Configurations.Add(new PrfAlbaranQualityConfiguration());
            modelBuilder.Configurations.Add(new PrfAlbaranCaliberConfiguration());

            modelBuilder.Configurations.Add(new PrfMaterialReceptionConfiguration());
            modelBuilder.Configurations.Add(new PrfMaterialReceptionGangConfiguration());
            modelBuilder.Configurations.Add(new PrfMaterialReceptionTransportConfiguration());
            modelBuilder.Configurations.Add(new PrfWeighedByBatchConfiguration());
            //modelBuilder.Configurations.Add(new PrfDetailWeighedByBatchConfiguration());

            modelBuilder.Configurations.Add(new PrfLayetteIncidenceConfiguration());
            modelBuilder.Configurations.Add(new PrfLotProductionConfiguration());
            modelBuilder.Configurations.Add(new PrfLotProductionDetailConfiguration());
            modelBuilder.Configurations.Add(new PrfLotProductionDiscartConfiguration());
            modelBuilder.Configurations.Add(new PrfDetailDiscartLprConfiguration());
            modelBuilder.Configurations.Add(new SlsBoardingScheduleConfiguration());
            modelBuilder.Configurations.Add(new SlsBoardingScheduleDetailConfiguration());

            modelBuilder.Configurations.Add(new PrfReceptionFreshConfiguration());
            modelBuilder.Configurations.Add(new PrfReceptionFreshGangConfiguration());
            modelBuilder.Configurations.Add(new PrfReceptionFreshTransportConfiguration());

            modelBuilder.Configurations.Add(new PrfLotProdSupplyPalletConfiguration());
            modelBuilder.Configurations.Add(new PrfLotProdCalibratedSupplyConfiguration());
            modelBuilder.Configurations.Add(new PrfReasonableExpectationsConfiguration());

            modelBuilder.Configurations.Add(new PrfChamberConfiguration());
            modelBuilder.Configurations.Add(new PrfCoolingChamberConfiguration());

            modelBuilder.Configurations.Add(new PrfPackingConfiguration());
            modelBuilder.Configurations.Add(new PrfPackingDetailConfiguration());
            modelBuilder.Configurations.Add(new PrfSampleDamageCultiveConfiguration());

            modelBuilder.Configurations.Add(new PrfLotDiscartBrixConfiguration());
            modelBuilder.Configurations.Add(new PrfLotDiscartBrixDetailConfiguration());
            modelBuilder.Configurations.Add(new PrfLotDiscartBrixColorConfiguration());

            modelBuilder.Configurations.Add(new PrfDiscartDamageCultiveConfiguration());
            modelBuilder.Configurations.Add(new PrfAssignTurnWorkerDetailConfiguration());
            modelBuilder.Configurations.Add(new PrfLotDiscartDamageConfiguration());


            //abastecimiento
            modelBuilder.Configurations.Add(new PrfSupplyingConfiguration());
            modelBuilder.Configurations.Add(new PrfSupplyingDetailConfiguration());



            //MUESTREO POR DAÑOS
            modelBuilder.Configurations.Add(new PrfSampleQualityConfiguration());
            modelBuilder.Configurations.Add(new PrfSampleQualityDamageConfiguration());
            modelBuilder.Configurations.Add(new PrfSampleQualityDamageDetailConfiguration());
            modelBuilder.Configurations.Add(new PrfSampleQualityDamageHeadConfiguration());
            modelBuilder.Configurations.Add(new PrfSampleQualityDetailConfiguration());


            modelBuilder.Configurations.Add(new PrfPrintLabelConfiguration());
            modelBuilder.Configurations.Add(new PrfProcessLayetteConfiguration());
            modelBuilder.Configurations.Add(new PrfTurnConfiguration());
            modelBuilder.Configurations.Add(new PrfTurnReasonStopConfiguration());
            modelBuilder.Configurations.Add(new PrfTurnStopConfiguration());

            modelBuilder.Configurations.Add(new PrfTurnPresentationConfiguration());

            modelBuilder.Configurations.Add(new PrfActivityAreaConfiguration());
            modelBuilder.Configurations.Add(new PrfCreateLayetteDetailConfiguration());

            modelBuilder.Configurations.Add(new PrfTemperaturePalletPulpeConfiguration());


            modelBuilder.Configurations.Add(new PrfTagPresentationSupervisorConfiguration());

            modelBuilder.Configurations.Add(new PrfLayetteConfiguration());
            modelBuilder.Configurations.Add(new PrfLayetteDetailConfiguration());
            modelBuilder.Configurations.Add(new PrfLayetteReworkConfiguration());

            modelBuilder.Configurations.Add(new PrfAssignCaliberPersonConfiguration());


            //solicitud de pedido
            modelBuilder.Configurations.Add(new PrfOrderRequestCalibratedConfiguration());


            modelBuilder.Configurations.Add(new PrIncidenceContainerConfiguration());
            modelBuilder.Configurations.Add(new PrIncidenceLiquidationConfiguration());

            modelBuilder.Configurations.Add(new PrfTankConfiguration());
            modelBuilder.Configurations.Add(new PrfTankDetailConfiguration());

            modelBuilder.Configurations.Add(new PrfLayetteFrozenConfiguration());
            modelBuilder.Configurations.Add(new PrfLayetteFrozenDetailConfiguration());

            modelBuilder.Configurations.Add(new PrfAssignTurnWorKerLabelConfiguration());
            modelBuilder.Configurations.Add(new PrfBrixColorCultiveConfiguration());

            modelBuilder.Configurations.Add(new PrfLotDiscartDamageHeaderConfiguration());
            modelBuilder.Configurations.Add(new PrfPalletPrePackingDetailConfiguration());
            modelBuilder.Configurations.Add(new PrfWeighedParamConfigConfiguration());
            modelBuilder.Configurations.Add(new PrfTurnConfigConfiguration());
            modelBuilder.Configurations.Add(new PrfPresentationConfigConfiguration());

            modelBuilder.Configurations.Add(new PrfChamberPositionConfiguration());
            modelBuilder.Configurations.Add(new PrfTemperaturePalletEnvironmentConfiguration());
            modelBuilder.Configurations.Add(new PrfPalletPrePackingConfiguration());

            modelBuilder.Configurations.Add(new PrfLayettePositionConfiguration());

            modelBuilder.Configurations.Add(new PrfReceptionFreshUnloadConfiguration());
            modelBuilder.Configurations.Add(new PrfReceptionFreshUnloadStopConfiguration());

            modelBuilder.Configurations.Add(new PrfOrderRequestCalibratedDetailConfiguration());

            modelBuilder.Configurations.Add(new PrfMaintenanceGeneralConfiguration());

            modelBuilder.Configurations.Add(new PrfTimeCaliberConfiguration());

            modelBuilder.Configurations.Add(new PrfScaffoldConfiguration());
            modelBuilder.Configurations.Add(new PrfTagBalerConfiguration());
            modelBuilder.Configurations.Add(new PrfCreatePalletTempConfiguration());
            modelBuilder.Configurations.Add(new PrfCreatePalletTempMirrorConfiguration());
            modelBuilder.Configurations.Add(new MaintenanceZonLocationConfiguration());

            modelBuilder.Configurations.Add(new PrfAlbaranSapConfiguration());
            modelBuilder.Configurations.Add(new PrfAlbaranCaliberSapConfiguration());
            modelBuilder.Configurations.Add(new PrfChamberColumnConfiguration());
            modelBuilder.Configurations.Add(new PrfChamberRowsConfiguration());

            //Conteo de Etiquetas
            modelBuilder.Configurations.Add(new PrfCountingBoxesPresentationConfiguration());

            //ARMADO DE PESO POR HIDRATACION
            modelBuilder.Configurations.Add(new PrfArmedFinishedProductHydrationConfiguration());
            modelBuilder.Configurations.Add(new PrfReceptionFreshDataUpdateConfiguration());
            modelBuilder.Configurations.Add(new PrfReceptionFreshOrdersConfiguration());
            //modelBuilder.Configurations.Add(new SupplyingOfLotsConfiguration());

            modelBuilder.Conventions.Add(new FunctionsConvention<FreshProductionContext>("dbo"));

        }

        #endregion
    }
}
