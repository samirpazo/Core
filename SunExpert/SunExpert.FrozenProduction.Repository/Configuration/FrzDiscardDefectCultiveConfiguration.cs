using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzDiscardDefectCultiveConfiguration : EntityTypeConfiguration<FrzDiscardDefectCultive>
    {
        public FrzDiscardDefectCultiveConfiguration() : this("dbo") { }

        public FrzDiscardDefectCultiveConfiguration(string schema)
        {
            ToTable("FrzDiscardDefectCultive", schema);
            HasKey(x => x.DdcID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzDiscardDefectCultive_I")
                )
                .Update(u =>
                    u.HasName("FrzDiscardDefectCultive_U")
                )
            );
        }
    }
}
