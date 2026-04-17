using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    class LgsReferralGuideRelatedDocumentConfiguration : EntityTypeConfiguration<LgsReferralGuideRelatedDocument>
    {
        public LgsReferralGuideRelatedDocumentConfiguration() : this("dbo") { }

        public LgsReferralGuideRelatedDocumentConfiguration(string schema)
        {
            ToTable("LgsReferralGuideRelatedDocument", schema);
            HasKey(x => x.RdoID);
            Property(x => x.RdoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.LgsReferralGuide).WithMany(a => a.LgsReferralGuideRelatedDocuments).HasForeignKey<int>(b => (int)b.RegID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsReferralGuideRelatedDocument_I"))
                .Update(u => u.HasName("LgsReferralGuideRelatedDocument_U"))
            );
        }
    }
}
