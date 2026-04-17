using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public class TasAsignmentSuperviceForemaConfiguration : EntityTypeConfiguration<TasAsignmentSuperviceForeman>
    {
        public TasAsignmentSuperviceForemaConfiguration() : this("dbo") { }
        public TasAsignmentSuperviceForemaConfiguration(string schema)
        {
            ToTable("TasAsignmentSuperviceForeman", schema);
            HasKey(x => x.AsfID);
            Property(x => x.AsfID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //HasMany(e => e.DetailSuperviceForeman).WithRequired(e => e.SuperviceForemen);

            MapToStoredProcedures(x => x.Insert(i => i.HasName("TasAsignmentSuperviceForeman_I")
            .Parameter(p => p.NtpSuperviceID, "NtpSuperviceID")
            .Parameter(p => p.NtpForemanID, "NtpForemanID")
            .Parameter(P => P.SecStatus, "SecStatus")
            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            .Parameter(p => p.SecCreate, "SecCreate")
            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            .Parameter(p => p.SecUpdate, "SecUpdate")
            )
            .Update(u =>
            u.HasName("TasAsignmentSuperviceForeman_U")
            .Parameter(p => p.AsfID, "AsfID")
            .Parameter(p => p.NtpSuperviceID, "NtpSuperviceID")
            .Parameter(p => p.NtpForemanID, "NtpForemanID")
            .Parameter(P => P.SecStatus, "SecStatus")
            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            .Parameter(p => p.SecCreate, "SecCreate")
            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            .Parameter(p => p.SecUpdate, "SecUpdate")
            )
            );
        }
    }
}
