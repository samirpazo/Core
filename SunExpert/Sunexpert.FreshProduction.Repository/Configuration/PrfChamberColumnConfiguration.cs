using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfChamberColumnConfiguration : EntityTypeConfiguration<PrfChamberColumn>
    {
        public PrfChamberColumnConfiguration() : this("dbo")
        {

        }

        public PrfChamberColumnConfiguration(string schema)
        {
            ToTable("PrfChamberColumn", schema);
            HasKey(x => x.ChcID);
            Property(x => x.ChcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfChamberColumn_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfChamberColumn_U")
                )
            );
        }
    }
}
