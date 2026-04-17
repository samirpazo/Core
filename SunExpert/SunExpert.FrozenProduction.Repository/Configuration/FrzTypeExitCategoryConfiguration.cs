using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal class FrzTypeExitCategoryConfiguration : EntityTypeConfiguration<FrzTypeExitCategory>
    {
        public FrzTypeExitCategoryConfiguration() : this("dbo") { }

        public FrzTypeExitCategoryConfiguration(string schema)
        {
            ToTable("FrzCtnExitCategory", schema);
            HasKey(x => x.CecID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnExitCategory_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnExitCategory_U")
                )
            );
        }
    }
}
