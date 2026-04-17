using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnDangerSSTRecommendationConfiguration : EntityTypeConfiguration<HmnDangerSSTRecommendation>
    {
        public HmnDangerSSTRecommendationConfiguration() : this("dbo")
        {

        }

        public HmnDangerSSTRecommendationConfiguration(string schema)
        {
            ToTable("HmnDangerSSTRecommendation", schema);
            HasKey(x => x.DsrID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnDangerSSTRecommendation_I"))
                .Update(u => u.HasName("dbo.HmnDangerSSTRecommendation_U"))
            );
        }
    }
}
