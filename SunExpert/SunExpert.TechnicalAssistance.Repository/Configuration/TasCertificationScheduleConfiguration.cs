using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public sealed class TasCertificationScheduleConfiguration : EntityTypeConfiguration<TasCertificationSchedule>
    {
        public TasCertificationScheduleConfiguration() : this("dbo") { }

        public TasCertificationScheduleConfiguration(string schema)
        {
            ToTable("TasCertificationSchedule");
            HasKey(x => x.CsID);
            Property(x => x.CsID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasCertificationSchedule_I")
                        .Parameter(p => p.TcID, "TcID")
                        .Parameter(p => p.TcdID, "TcdID")
                        .Parameter(p => p.CsDate, "CsDate")
                        .Parameter(p => p.CsStatus, "CsStatus")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

                .Update(u =>
                    u.HasName("dbo.TasCertificationSchedule_U")
                        .Parameter(p => p.CsID, "CsID")
                        .Parameter(p => p.TcID, "TcID")
                        .Parameter(p => p.TcdID, "TcdID")
                        .Parameter(p => p.CsDate, "CsDate")
                        .Parameter(p => p.CsStatus, "CsStatus")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }
    }
}
