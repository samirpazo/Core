using SunExpert.FrozenProduction.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzDefectsProcessConfiguration : EntityTypeConfiguration<FrzDefectsProcess>
    {
        public FrzDefectsProcessConfiguration() : this("dbo") { }

        public FrzDefectsProcessConfiguration(string schema)
        {
            ToTable("FrzDefectsProcess", schema);
            HasKey(x => x.DfpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzDefectsProcess_I")
                )
                .Update(u =>
                    u.HasName("FrzDefectsProcess_U")
                )
            );
        }
    }
}
