using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasTruckTransportCostConfiguration : EntityTypeConfiguration<TasTruckTransportCost>
    {
        public TasTruckTransportCostConfiguration() : this("dbo") { }

        public TasTruckTransportCostConfiguration(string schema)
        {
            ToTable("TasTruckTransportCost");
            HasKey(x => x.TtcID);
            Property(x => x.TtcCost).HasPrecision(14, 4);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                       i.HasName("TasTruckTransportCost_I")
                    )
                .Update(u =>
                    u.HasName("TasTruckTransportCost_U")
                )
            );
        }
    }
}
