using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzAssemblyStaticConfiguration : EntityTypeConfiguration<FrzAssemblyStatic>
    {
        public FrzAssemblyStaticConfiguration() : this("dbo") { }

        public FrzAssemblyStaticConfiguration(string shema)
        {
            ToTable("FrzCtnAssemblyStatic", shema);
            HasKey(x => x.FasID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzAssemblyStatic_I")
                )
            .Update(u => u.HasName("FrzAssemblyStatic_U"))
            );
        }
    }
}
