using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository
{
    public class LgsReferralGuideConfiguration : EntityTypeConfiguration<LgsReferralGuide>
    {
        public LgsReferralGuideConfiguration() : this("dbo") { }

        public LgsReferralGuideConfiguration(string schema)
        {
            ToTable("LgsReferralGuide", schema);
            HasKey(x => x.RegID);
            Property(x => x.RegID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsReferralGuide_I"))
                .Update(u => u.HasName("LgsReferralGuide_U"))
            );
        }
    }
}
