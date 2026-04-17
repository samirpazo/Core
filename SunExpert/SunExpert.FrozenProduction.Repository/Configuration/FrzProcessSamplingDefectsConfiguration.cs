using SunExpert.FrozenProduction.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzProcessSamplingDefectsConfiguration : EntityTypeConfiguration<FrzProcessSamplingDefects>
    {
        public FrzProcessSamplingDefectsConfiguration() : this("dbo") { }

        public FrzProcessSamplingDefectsConfiguration(string schema)
        {
            ToTable("FrzProcessSamplingDefects", schema);

            HasKey(x => x.PsdID);

            HasRequired(d => d.FrzProcessSamplingDetail)
                .WithMany(p => p.FrzProcessSamplingDefects)
                .HasForeignKey(d => d.PsgID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzProcessSamplingDefects_I")
                )
                .Update(u =>
                    u.HasName("FrzProcessSamplingDefects_U")
                )
            );
        }
    }

}
