using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsReferralGuideDetailConfiguration : EntityTypeConfiguration<LgsReferralGuideDetail>
    {
        public LgsReferralGuideDetailConfiguration() : this("dbo") { }

        public LgsReferralGuideDetailConfiguration(string schema)
        {
            ToTable("LgsReferralGuideDetail", schema);
            HasKey(x => x.RgdID);
            Property(x => x.RgdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.LgsReferralGuide).WithMany(a => a.LgsReferralGuideDetails).HasForeignKey<int>(b => (int)b.RegID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsReferralGuideDetail_I"))
                .Update(u => u.HasName("LgsReferralGuideDetail_U"))
            );
        }
    }
}
