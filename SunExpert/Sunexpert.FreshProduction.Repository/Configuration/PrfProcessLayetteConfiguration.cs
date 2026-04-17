using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfProcessLayetteConfiguration : EntityTypeConfiguration<PrfProcessLayette>
    {
        public PrfProcessLayetteConfiguration() : this("dbo") { }
        public PrfProcessLayetteConfiguration(string schema)
        {
            ToTable("dbo.PrfProcessLayette", schema);
            HasKey(x => x.PlyID);
            Property(x => x.PlyID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x => x.Insert(i => i.HasName("PrfProcessLayette_I")
            .Parameter(p => p.TypeTank, "TypeTank")
            .Parameter(P => P.PlyPositionTank, "PlyPositionTank")

            )

            .Update(u => u.HasName("Update"))
            );
        }
    }
}
