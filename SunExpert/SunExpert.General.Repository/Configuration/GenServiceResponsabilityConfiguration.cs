using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository
{
    internal sealed class GenServiceResponsabilityConfiguration : EntityTypeConfiguration<GenServiceResponsability>
    {
        public GenServiceResponsabilityConfiguration() : this("dbo") { }
        public GenServiceResponsabilityConfiguration(string schema)
        {
            ToTable("GenServiceResponsability", schema);
            HasKey(x => x.RpdID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.GenServiceResponsability_I"))
                .Update(u => u.HasName("dbo.GenServiceResponsability_U"))
            );
        }
    }
}
