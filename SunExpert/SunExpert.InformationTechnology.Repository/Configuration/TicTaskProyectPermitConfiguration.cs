using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicTaskProyectPermitConfiguration : EntityTypeConfiguration<TicTaskProyectPermit>
    {
        public TicTaskProyectPermitConfiguration() : this("dbo") { }

        public TicTaskProyectPermitConfiguration(string schema)
        {
            ToTable("TicTaskProyectPermit", schema);
            HasKey(x => x.TppID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicTaskProyectPermit_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicTaskProyectPermit_U")
                )
            );
        }
    }
}


