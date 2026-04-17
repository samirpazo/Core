using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzProductionGroupConfiguration : EntityTypeConfiguration<FrzProductionGroup>
    {
        public FrzProductionGroupConfiguration() : this("dbo") { }

        public FrzProductionGroupConfiguration(string schema)
        {
            ToTable("FrzProductionGroup", schema);
            HasKey(x => x.PdgID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzProductionGroup_I")
                )
                .Update(u =>
                    u.HasName("FrzProductionGroup_U")
                )
            );
        }
    }
}
