using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzDamageJabaConfiguration : EntityTypeConfiguration<FrzDamageJaba>
    {
        public FrzDamageJabaConfiguration() : this("dbo") { }

        public FrzDamageJabaConfiguration(string schema)
        {
            ToTable("FrzDamageJaba");
            HasKey(x => x.DmgID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzDamageJaba_I")
                )
            .Update(u =>
                u.HasName("FrzDamageJaba_U")
               )
            );
        }
    }
}
