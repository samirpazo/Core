using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicTaskProyectTargetConfiguration : EntityTypeConfiguration<TictaskProyectTarget>
    {
        public TicTaskProyectTargetConfiguration() : this("dbo") { }

        public TicTaskProyectTargetConfiguration(string schema)
        {
            ToTable("TictaskProyectTarget", schema);
            HasKey(x => x.TpoID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TictaskProyectTarget_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TictaskProyectTarget_U")
                )
            );
        }
    }
}





