using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicComponentConfiguration : EntityTypeConfiguration<TicComponent>
    {

        public TicComponentConfiguration() : this("dbo") { }

        public TicComponentConfiguration(string schema)
        {
            ToTable("TicComponent", schema);
            HasKey(x => x.CptID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicComponent_I")
                )
                .Update(u =>
                    u.HasName("dbo.TicComponent_U")
                )
            );
        }

    }
}
