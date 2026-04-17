using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicSprintConfiguration : EntityTypeConfiguration<TicSprint>
    {
        public TicSprintConfiguration() : this("dbo") { }

        public TicSprintConfiguration(string schema)
        {
            ToTable("TicSprint", schema);
            HasKey(x => x.TspID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicSprint_I")
                 )
                .Update(u =>
                    u.HasName("dbo.TicSprint_U")
                )
            );
        }
    }
}
