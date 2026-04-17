using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasTransportZonKmConfiguration : EntityTypeConfiguration<TasTransportZonKm>
    {
        public TasTransportZonKmConfiguration() : this("dbo") { }

        public TasTransportZonKmConfiguration(string schema)
        {
            ToTable("TasTransportZonKm", schema);
            HasKey(x => x.TrzID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasTransportZonKm_I")
               ).Update(u =>
                    u.HasName("dbo.TasTransportZonKm_U")
               ));

        }
    }
}
