using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzChamberCustomerBrandDetailConfiguration : EntityTypeConfiguration<FrzChamberCustomerBrandDetail>
    {
        public FrzChamberCustomerBrandDetailConfiguration() : this("dbo") { }

        public FrzChamberCustomerBrandDetailConfiguration(string schema)
        {
            ToTable("FrzChamberCustomerBrandDetail", schema);
            HasKey(x => x.CbdID);
            HasRequired(b => b.FrzChamberCustomerBrand).WithMany(a => a.FrzChamberCustomerBrandDetail).HasForeignKey<int>(b => (int)b.CcbID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzChamberCustomerBrandDetail_I")
                )
                .Update(u =>
                    u.HasName("FrzChamberCustomerBrandDetail_U")
                )
            );
        }
    }
}
