using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzAssemblyBigBoxConfiguration : EntityTypeConfiguration<FrzAssemblyBigBox>
    {
        public FrzAssemblyBigBoxConfiguration() : this("dbo") { }

        public FrzAssemblyBigBoxConfiguration(string shema)
        {
            ToTable("FrzAssemblyBigBox", shema);
            HasKey(x => x.AbbID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzAssemblyBigBox_I")
                )
            .Update(u => u.HasName("FrzAssemblyBigBox_U"))
            );
        }
    }
}
