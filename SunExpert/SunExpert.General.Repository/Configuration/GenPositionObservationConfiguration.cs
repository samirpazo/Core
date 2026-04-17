using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    internal sealed class GenPositionObservationConfiguration : EntityTypeConfiguration<GenPositionObservation>
    {
        public GenPositionObservationConfiguration() : this("dbo") { }

        public GenPositionObservationConfiguration(string schema)
        {
            ToTable("GenPositionObservation", schema);
            HasKey(x => x.PsoID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("GenPositionObservation_I")
                )
                .Update(u =>
                    u.HasName("GenPositionObservation_U")
                )
            );
        }
    }
}
