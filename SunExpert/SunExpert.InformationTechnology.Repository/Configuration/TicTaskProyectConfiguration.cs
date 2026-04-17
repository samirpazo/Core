using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicTaskProyectConfiguration : EntityTypeConfiguration<TicTaskProyect>
    {
        public TicTaskProyectConfiguration() : this("dbo") { }

        public TicTaskProyectConfiguration(string schema)
        {
            ToTable("TicTaskProyect", schema);
            HasKey(x => x.TkpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicTaskProyect_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicTaskProyect_U")
                )
            );
        }
    }
}
