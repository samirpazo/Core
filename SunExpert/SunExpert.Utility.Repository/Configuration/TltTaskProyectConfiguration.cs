using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository.Configuration
{
    internal sealed class TltTaskProyectConfiguration : EntityTypeConfiguration<TltTaskProyect>
    {
        public TltTaskProyectConfiguration() : this("dbo") { }

        public TltTaskProyectConfiguration(string schema)
        {
            ToTable("TltTaskProyect", schema);
            HasKey(x => x.TkpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TltTaskProyect_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TltTaskProyect_U")
                )
            );
        }
    }
}
