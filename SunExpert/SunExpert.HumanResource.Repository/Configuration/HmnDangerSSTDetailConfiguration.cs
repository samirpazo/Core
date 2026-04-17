using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnDangerSSTDetailConfiguration : EntityTypeConfiguration<HmnDangerSSTDetail>
    {
        public HmnDangerSSTDetailConfiguration() : this("dbo")
        {

        }

        public HmnDangerSSTDetailConfiguration(string schema)
        {
            ToTable("HmnDangerSSTDetail", schema);
            HasKey(x => x.DsdID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnDangerSSTDetail_I"))
                .Update(u => u.HasName("dbo.HmnDangerSSTDetail_U"))
            );
        }
    }
}
