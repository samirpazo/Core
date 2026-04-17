using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzObservationsPackingConfiguration : EntityTypeConfiguration<FrzObservationsPacking>
    {
        public FrzObservationsPackingConfiguration() : this("dbo") { }

        public FrzObservationsPackingConfiguration(string schema)
        {
            ToTable("FrzObservationsPacking", schema);
            HasKey(x => x.FopID);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzObservationsPacking_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzObservationsPacking_U")
                )

            );
        }
    }
}
