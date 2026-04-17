using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfPackingConfiguration : EntityTypeConfiguration<PrfPacking>
    {
        public PrfPackingConfiguration() : this("dbo") { }
        public PrfPackingConfiguration(string schema)
        {
            ToTable("PrfPallet", schema);
            HasKey(x => x.PltID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfPacking_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfPacking_U")
                )
            );
        }
    }
}
