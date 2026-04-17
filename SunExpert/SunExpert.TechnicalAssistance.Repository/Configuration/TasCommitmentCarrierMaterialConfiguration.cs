using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasCommitmentCarrierMaterialConfiguration : EntityTypeConfiguration<TasCommitmentCarrierMaterial>
    {
        public TasCommitmentCarrierMaterialConfiguration() : this("dbo") { }

        public TasCommitmentCarrierMaterialConfiguration(string schema)
        {
            ToTable("TasCommitmentCarrierMaterial", schema);
            HasKey(x => x.CcmID);
            Property(x => x.CcmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasCommitmentCarrierMaterial_I")
                    .Parameter(p => p.DrvID, "DrvID")
                    .Parameter(p => p.ArtID, "ArtID")
                    .Parameter(p => p.CcmCount, "CcmCount")
                    .Parameter(p => p.CcmCampaignNumber, "CcmCampaignNumber")
                    .Parameter(p => p.CcmStatus, "CcmStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

                .Update(u =>
                    u.HasName("dbo.TasCommitmentCarrierMaterial_U")
                    .Parameter(p => p.CcmID, "CcmID")
                    .Parameter(p => p.DrvID, "DrvID")
                    .Parameter(p => p.ArtID, "ArtID")
                    .Parameter(p => p.CcmCount, "CcmCount")
                    .Parameter(p => p.CcmCampaignNumber, "CcmCampaignNumber")
                    .Parameter(p => p.CcmStatus, "CcmStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );

        }


    }
}
