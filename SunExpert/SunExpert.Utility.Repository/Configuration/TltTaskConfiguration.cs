using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository.Configuration
{
    internal sealed class TltTaskConfiguration : EntityTypeConfiguration<TltTask>
    {
        public TltTaskConfiguration() : this("dbo") { }

        public TltTaskConfiguration(string schema)
        {
            ToTable("TltTask", schema);
            HasKey(x => x.TskID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TltTask_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TltTask_U")
                )
            );
        }
    }
}
