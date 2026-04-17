using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasTransportConfiguration : EntityTypeConfiguration<TasTransport>
    {
        public TasTransportConfiguration() : this("dbo") { }
        public TasTransportConfiguration(string schema)
        {
            ToTable("TasHarvestScheduleTransport", schema);
            HasKey(x => x.TptId);
            Property(x => x.TptId).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            HasRequired(b => b.TasHarvestSchedule).WithMany(a => a.DetailsTransport).HasForeignKey<int>((b) => (int)b.HvsID);

            MapToStoredProcedures(x =>
              x.Insert(i =>
              i.HasName("dbo.TasHarvestScheduleTransport_I")
              // .Parameter(p => p.TptId, "TptId")
              .Parameter(p => p.HvsID, "HvsID")
              .Parameter(p => p.TptEnrollment, "TptEnrollment")
              .Parameter(p => p.TptVehicle, "TptVehicle")
              .Parameter(p => p.TptDriver, "TptDriver")
              .Parameter(p => p.TptTon, "TptTon")
              .Parameter(p => p.TypeLoad, "TypeLoad")
              .Parameter(p => p.SecStatus, "SecStatus")
            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            ).Update(u =>
            u.HasName("dbo.TasHarvestScheduleTransport_U")
                .Parameter(p => p.HvsID, "HvsID")
                .Parameter(p => p.TptEnrollment, "TptEnrollment")
                .Parameter(p => p.TptVehicle, "TptVehicle")
                .Parameter(p => p.TptDriver, "TptDriver")
                .Parameter(p => p.TptTon, "TptTon")
                .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
             ));
        }
    }
}
