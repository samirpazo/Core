using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository.Configuration
{
    internal sealed class TltTaskProyectPermitConfiguration : EntityTypeConfiguration<TltTaskProyectPermit>
    {
        public TltTaskProyectPermitConfiguration() : this("dbo") { }

        public TltTaskProyectPermitConfiguration(string schema)
        {
            ToTable("TltTaskProyectPermit", schema);
            HasKey(x => x.TppID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TltTaskProyectPermit_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TltTaskProyectPermit_U")
                )
            );
        }
    }
}
