using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzChamberCustomerBrandConfiguration : EntityTypeConfiguration<FrzChamberCustomerBrand>
    {
        public FrzChamberCustomerBrandConfiguration() : this("dbo") { }

        public FrzChamberCustomerBrandConfiguration(string schema)
        {
            ToTable("FrzChamberCustomerBrand", schema);
            HasKey(x => x.CcbID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzChamberCustomerBrand_I")
                )
                .Update(u =>
                    u.HasName("FrzChamberCustomerBrand_U")
                )
            );
        }
    }
}
