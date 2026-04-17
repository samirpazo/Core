using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzProductionGroupDetailConfiguration : EntityTypeConfiguration<FrzProductionGroupDetail>
    {
        public FrzProductionGroupDetailConfiguration() : this("dbo") { }

        public FrzProductionGroupDetailConfiguration(string schema)
        {
            ToTable("FrzProductionGroupDetail", schema);
            HasKey(x => x.PgdID);
            HasRequired(b => b.FrzProductionGroup).WithMany(a => a.FrzProductionGroupDetail).HasForeignKey<int>(b => (int)b.PdgID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzProductionGroupDetail_I")
                )
                .Update(u =>
                    u.HasName("FrzProductionGroupDetail_U")
                )
            );
        }
    }
}
