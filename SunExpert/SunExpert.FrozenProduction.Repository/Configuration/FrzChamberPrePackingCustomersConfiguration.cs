using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzChamberPrePackingCustomersConfiguration : EntityTypeConfiguration<FrzChamberPrePackingCustomers>
    {
        public FrzChamberPrePackingCustomersConfiguration() : this("dbo") { }

        public FrzChamberPrePackingCustomersConfiguration(string shema)
        {
            ToTable("FrzChamberPrePackingCustomers", shema);
            HasKey(x => x.PpcID);

            HasRequired(b => b.PrePacking).WithMany(a => a.ListClient).HasForeignKey<int>(b => (int)b.CppID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzChamberPrePackingCustomers_I")
                )
            .Update(u => u.HasName("FrzChamberPrePackingCustomers_U"))
            );
        }
    }
}
