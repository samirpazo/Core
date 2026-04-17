using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository
{
    internal sealed class GenCampaignAreaConfiguration : EntityTypeConfiguration<GenCampaignArea>
    {
        public GenCampaignAreaConfiguration() : this("dbo") { }

        public GenCampaignAreaConfiguration(string schema)
        {
            ToTable("GenCampaignArea", schema);
            HasKey(x => x.CmaID);
            Property(x => x.CmaID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("GenCampaignArea_I"))
                .Update(u => u.HasName("GenCampaignArea_U"))
            );
        }
    }
}
