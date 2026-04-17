using SunExpert.SupplyChain.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.SupplyChain.Repository.Configuration
{
    public class SpcTrafficViolationConfiguration : EntityTypeConfiguration<SpcTrafficViolation>
    {
        public SpcTrafficViolationConfiguration(): this("dbo") { }

        public SpcTrafficViolationConfiguration(string schema)
        {
            ToTable("SpcTrafficViolations", schema);
            HasKey(x => x.TrvID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.SpcTrafficViolations_I"))
                .Update(u => u.HasName("dbo.SpcTrafficViolations_U"))
            );
        }
    }
}
