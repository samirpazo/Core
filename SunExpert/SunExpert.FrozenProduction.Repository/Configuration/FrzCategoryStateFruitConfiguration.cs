using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzCategoryStateFruitConfiguration : EntityTypeConfiguration<FrzCategoryStateFruit>
    {
        public FrzCategoryStateFruitConfiguration() : this("dbo") { }

        public FrzCategoryStateFruitConfiguration(string schema)
        {
            ToTable("FrzCategoryStateFruit");
            HasKey(x => x.CsfID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                    i.HasName("FrzCategoryStateFruit_I")
               )
              .Update(u =>
                   u.HasName("FrzCategoryStateFruit_U")
               )
            );
        }
    }
}
