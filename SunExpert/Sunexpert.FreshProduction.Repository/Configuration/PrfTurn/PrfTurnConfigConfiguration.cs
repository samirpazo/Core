using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfTurnConfigConfiguration : EntityTypeConfiguration<PrfTurnConfig>
    {
        public PrfTurnConfigConfiguration() : this("dbo") { }

        public PrfTurnConfigConfiguration(string schema)
        {
            ToTable("PrfTurnConfig", schema);
            HasKey(x => x.TcgID);
            Property(x => x.TcgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfTurnConfig_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfTurnConfig_U")
               )
            );
        }
    }
}
