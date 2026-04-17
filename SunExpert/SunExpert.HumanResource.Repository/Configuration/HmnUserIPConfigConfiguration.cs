using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnUserIPConfigConfiguration : EntityTypeConfiguration<HmnUserIPConfig>
    {
        public HmnUserIPConfigConfiguration() : this("dbo")
        {

        }

        public HmnUserIPConfigConfiguration(string schema)
        {
            ToTable("HmnUserIPConfig", schema);
            HasKey(x => x.UicID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnUserIPConfig_S"))
                .Update(u => u.HasName("dbo.HmnUserIPConfig_U"))
            );
        }
    }
}


