using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{

    internal sealed class FrzProcessSamplingDetailConfiguration : EntityTypeConfiguration<FrzProcessSamplingDetail>
    {
        public FrzProcessSamplingDetailConfiguration() : this("dbo") { }

        public FrzProcessSamplingDetailConfiguration(string schema)
        {
            ToTable("FrzProcessSamplingDetail", schema);
            HasKey(x => x.PsgID);
            HasRequired(b => b.FrzProcessSampling).WithMany(a => a.FrzProcessSamplingDetail).HasForeignKey<int>(b => (int)b.PcsID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzProcessSamplingDetail_I")
                )
                .Update(u =>
                    u.HasName("FrzProcessSamplingDetail_U")
                )
            );
        }
    }
}
