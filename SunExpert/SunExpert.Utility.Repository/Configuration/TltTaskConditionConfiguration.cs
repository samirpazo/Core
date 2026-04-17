using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository.Configuration
{
    internal sealed class TltTaskConditionConfiguration : EntityTypeConfiguration<TltTaskCondition>
    {
        public TltTaskConditionConfiguration() : this("dbo") { }

        public TltTaskConditionConfiguration(string schema)
        {
            ToTable("TltTaskCondition", schema);
            HasKey(x => x.TkcID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TltTaskCondition_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TltTaskCondition_Up")
                )
            );
        }
    }
}
