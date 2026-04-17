using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasReceptionSurveillanceTransportConfiguration : EntityTypeConfiguration<TasReceptionSurveillanceTransport>
    {
        public TasReceptionSurveillanceTransportConfiguration() : this("dbo") { }
        public TasReceptionSurveillanceTransportConfiguration(string schema)
        {
            ToTable("TasReceptionSurveilanceTransport", schema);
            HasKey(x => x.RcsTptID);
            HasRequired(b => b.TasReceptionSurveillance).WithMany(a => a.itemsVehicle).HasForeignKey(b => b.RcsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasReceptionSurveillanceTransport_I")
                )
                .Update(u =>
                    u.HasName("dbo.TasReceptionSurveillanceTransport_U")
                )
            );
        }
    }
}
