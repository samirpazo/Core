using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    class LgsReferralGuideVehicleConfiguration : EntityTypeConfiguration<LgsReferralGuideVehicle>
    {
        public LgsReferralGuideVehicleConfiguration() : this("dbo") { }

        public LgsReferralGuideVehicleConfiguration(string schema)
        {
            ToTable("LgsReferralGuideVehicle", schema);
            HasKey(x => x.RgvID);
            Property(x => x.RgvID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.LgsReferralGuide).WithMany(a => a.LgsReferralGuideVehicles).HasForeignKey<int>(b => (int)b.RegID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsReferralGuideVehicle_I"))
                .Update(u => u.HasName("LgsReferralGuideVehicle_U"))
            );
        }
    }
}
