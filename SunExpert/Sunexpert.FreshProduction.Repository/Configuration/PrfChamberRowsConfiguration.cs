using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfChamberRowsConfiguration : EntityTypeConfiguration<PrfChamberRows>
    {
        public PrfChamberRowsConfiguration() : this("dbo")
        {

        }

        public PrfChamberRowsConfiguration(string schema)
        {
            ToTable("PrfChamberRows", schema);
            HasKey(x => x.ChrID);
            Property(x => x.ChrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfChamberRows_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfChamberRows_U")
                )
            );
        }
    }
}
