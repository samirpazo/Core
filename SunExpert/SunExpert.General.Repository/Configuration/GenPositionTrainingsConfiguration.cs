using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository
{
    internal sealed class GenPositionTrainingsConfiguration : EntityTypeConfiguration<GenPositionTrainings>
    {
        public GenPositionTrainingsConfiguration() : this("dbo") { }
        public GenPositionTrainingsConfiguration(string schema)
        {
            ToTable("GenPositionTrainings", schema);
            HasKey(x => x.TnsID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.GenPositionTrainings_I"))
                .Update(u => u.HasName("dbo.GenPositionTrainings_U"))
            );
        }
    }
}
