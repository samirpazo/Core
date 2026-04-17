using SunExpert.SupplyChain.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.SupplyChain.Repository.Configuration
{
    public class SpcCarrierConfiguration : EntityTypeConfiguration<SpcCarrier>
    {
        public SpcCarrierConfiguration() : this("dbo") { }

        public SpcCarrierConfiguration(string schema)
        {
            ToTable("SpcCarriers", schema);
            HasKey(x => x.SpcID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.SpcCarriers_I"))
                .Update(u => u.HasName("dbo.SpcCarriers_U"))
            );
        }

    }
}
