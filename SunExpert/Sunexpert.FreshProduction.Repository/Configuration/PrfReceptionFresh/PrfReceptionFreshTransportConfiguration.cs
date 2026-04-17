using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfReceptionFreshTransportConfiguration : EntityTypeConfiguration<PrfReceptionFreshTransport>
    {
        public PrfReceptionFreshTransportConfiguration() : this("dbo") { }
        public PrfReceptionFreshTransportConfiguration(string schema)
        {
            ToTable("PrfReceptionFreshTransport", schema);
            HasKey(x => x.RcfTptID);
            HasRequired(b => b.PrfReceptionFresh).WithMany(a => a.itemsVehicle).HasForeignKey(b => b.RcfID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfReceptionFreshTransport_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfReceptionFreshTransport_U")
                )
            );
        }
    }
}
