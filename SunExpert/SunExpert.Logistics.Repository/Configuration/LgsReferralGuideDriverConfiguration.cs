using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    class LgsReferralGuideDriverConfiguration : EntityTypeConfiguration<LgsReferralGuideDriver>
    {
        public LgsReferralGuideDriverConfiguration() : this("dbo") { }

        public LgsReferralGuideDriverConfiguration(string schema)
        {
            ToTable("LgsReferralGuideDriver", schema);
            HasKey(x => x.RdrID);
            Property(x => x.RdrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.LgsReferralGuide).WithMany(a => a.LgsReferralGuideDrivers).HasForeignKey<int>(b => (int)b.RegID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsReferralGuideDriver_I"))
                .Update(u => u.HasName("LgsReferralGuideDriver_U"))
            );
        }
    }
}
