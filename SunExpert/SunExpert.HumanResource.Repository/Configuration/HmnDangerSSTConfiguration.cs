using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnDangerSSTConfiguration : EntityTypeConfiguration<HmnDangerSST>
    {
        public HmnDangerSSTConfiguration() : this("dbo")
        {

        }

        public HmnDangerSSTConfiguration(string schema)
        {
            ToTable("HmnDangerSST", schema);
            HasKey(x => x.DgsID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnDangerSST_I"))
                .Update(u => u.HasName("dbo.HmnDangerSST_U"))
            );
        }
    }
}
