using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfMaterialReceptionConfiguration : EntityTypeConfiguration<PrfMaterialReception>
    {
        public PrfMaterialReceptionConfiguration() : this("dbo") { }

        public PrfMaterialReceptionConfiguration(string schema)
        {
            ToTable("PrfMaterialReception", schema);
            HasKey(x => x.MarID);
            Property(x => x.MarID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfMaterialReception_I")

                        //.Parameter(p => p.MarID, "MarID")
                        .Parameter(p => p.RcsID, "RcsID")
                        .Parameter(p => p.HvsID, "HvsID")
                        .Parameter(p => p.MarDateReceptionMaterial, "MarDateReceptionMaterial")
                        .Parameter(p => p.MarTimeEntry, "MarTimeEntry")
                        .Parameter(p => p.MarNumberHarvestGuide, "MarNumberHarvestGuide")
                        .Parameter(p => p.MarNumberReferralGuide, "MarNumberReferralGuide")
                        .Parameter(p => p.MarNumberFerralGuideDriver, "MarNumberFerralGuideDriver")
                        .Parameter(p => p.MarNumberFerralGuideMaterials, "MarNumberFerralGuideMaterials")
                        .Parameter(p => p.MarNumberFerralGuideDriverMaterials, "MarNumberFerralGuideDriverMaterials")
                        .Parameter(p => p.MarSunshineSeal, "MarSunshineSeal")
                        .Parameter(p => p.MarSenasaSeal, "MarSenasaSeal")
                        .Parameter(p => p.MarDateHarvestSchedule, "MarDateHarvestSchedule")
                        .Parameter(p => p.MarDateReception, "MarDateReception")
                        .Parameter(p => p.TypeProcessingPlant, "TypeProcessingPlant")
                        .Parameter(p => p.TypeBaler, "TypeBaler")
                        .Parameter(p => p.MarObservations, "MarObservations")
                        .Parameter(p => p.MarHarvestedCotsQuantity, "MarHarvestedCotsQuantity")
                        //.Parameter(p => p.SecCreate, "SecCreate") // f y h del registro
                        //.Parameter(p => p.SecUpdate, "SecUpdate") // 
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.MarStatus, "MarStatus")
                        .Parameter(p => p.MarState, "MarState")
                        .Parameter(p => p.MarAddHeavy, "MarAddHeavy")

                        .Parameter(p => p.MarDestiny, "MarDestiny")
                        .Parameter(p => p.MarZone, "MarZone")

                        .Parameter(p => p.TypeCrop, "TypeCrop")
                        .Parameter(p => p.TypeCultive, "TypeCultive")
                        .Parameter(p => p.PrdID, "PrdID")
                        .Parameter(p => p.FagID, "FagID")
                        .Parameter(p => p.FltID, "FltID")
                        .Parameter(p => p.VrtID, "VrtID")
                         .Parameter(p => p.TypeCultive, "TypeCultive")
                        .Parameter(p => p.TypeDestiny, "TypeDestiny")
                        .Parameter(p => p.ZonID, "ZonID")
                    )

                .Update(u =>
                    u.HasName("dbo.PrfMaterialReception_U")
                        .Parameter(p => p.MarID, "MarID")
                        .Parameter(p => p.RcsID, "RcsID")
                        .Parameter(p => p.HvsID, "HvsID")
                        .Parameter(p => p.MarDateReceptionMaterial, "MarDateReceptionMaterial")
                        .Parameter(p => p.MarTimeEntry, "MarTimeEntry")
                        .Parameter(p => p.MarNumberHarvestGuide, "MarNumberHarvestGuide")
                        .Parameter(p => p.MarNumberReferralGuide, "MarNumberReferralGuide")
                        .Parameter(p => p.MarNumberFerralGuideDriver, "MarNumberFerralGuideDriver")
                        .Parameter(p => p.MarNumberFerralGuideMaterials, "MarNumberFerralGuideMaterials")
                        .Parameter(p => p.MarNumberFerralGuideDriverMaterials, "MarNumberFerralGuideDriverMaterials")
                        .Parameter(p => p.MarSunshineSeal, "MarSunshineSeal")
                        .Parameter(p => p.MarSenasaSeal, "MarSenasaSeal")
                        .Parameter(p => p.MarDateHarvestSchedule, "MarDateHarvestSchedule")
                        .Parameter(p => p.MarDateReception, "MarDateReception")
                        .Parameter(p => p.TypeProcessingPlant, "TypeProcessingPlant")
                        .Parameter(p => p.TypeBaler, "TypeBaler")
                        .Parameter(p => p.MarObservations, "MarObservations")
                        .Parameter(p => p.MarHarvestedCotsQuantity, "MarHarvestedCotsQuantity")
                        //.Parameter(p => p.SecCreate, "SecCreate") // f y h del registro
                        //.Parameter(p => p.SecUpdate, "SecUpdate") // 
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.MarStatus, "MarStatus")
                        .Parameter(p => p.MarState, "MarState")
                        .Parameter(p => p.MarAddHeavy, "MarAddHeavy")
                        .Parameter(p => p.MarDestiny, "MarDestiny")
                        .Parameter(p => p.MarZone, "MarZone")
                        .Parameter(p => p.TypeCrop, "TypeCrop")
                        .Parameter(p => p.TypeCultive, "TypeCultive")
                        .Parameter(p => p.PrdID, "PrdID")
                        .Parameter(p => p.FagID, "FagID")
                        .Parameter(p => p.FltID, "FltID")
                        .Parameter(p => p.VrtID, "VrtID")
                         .Parameter(p => p.TypeCultive, "TypeCultive")
                        .Parameter(p => p.TypeDestiny, "TypeDestiny")
                        .Parameter(p => p.ZonID, "ZonID")
                )
            );
        }

    }
}
