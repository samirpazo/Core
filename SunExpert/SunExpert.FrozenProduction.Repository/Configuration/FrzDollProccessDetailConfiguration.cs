using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzDollProccessDetailConfiguration : EntityTypeConfiguration<FrzDollProccessDetail>
    {
        public FrzDollProccessDetailConfiguration() : this("dbo") { }

        public FrzDollProccessDetailConfiguration(string schema)
        {
            ToTable("FrzDollProccessDetail", schema);
            HasKey(x => x.DldID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzDollProccessDetail_I")
                 )

                .Update(u =>
                    u.HasName("FrzDollProccessDetail_U")
                )

            );
        }
    }
}
