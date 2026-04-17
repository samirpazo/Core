using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository.Configuration
{
    internal sealed class TltTaskProyectTargetConfiguration : EntityTypeConfiguration<TltTaskProyectTarget>
    {
        public TltTaskProyectTargetConfiguration() : this("dbo") { }

        public TltTaskProyectTargetConfiguration(string schema)
        {
            ToTable("TltTaskProyectTarget", schema);
            HasKey(x => x.TpoID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TltTaskProyectTarget_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TltTaskProyectTarget_U")
                )
            );
        }
    }
}
