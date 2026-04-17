using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public class TasAsignmentSuperviceForemanDetailConfiguration : EntityTypeConfiguration<TasAsignmentSuperviceForemanDetail>
    {
        public TasAsignmentSuperviceForemanDetailConfiguration() : this("dbo") { }
        public TasAsignmentSuperviceForemanDetailConfiguration(string schema)
        {
            ToTable("TasAsignmentSuperviceForemanDetail", schema);
            HasKey(x => x.AsdIDM);
            Property(x => x.AsdIDM).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //HasRequired(b => b.SuperviceForemen).WithMany(a => a.DetailSuperviceForeman).HasForeignKey(b => b.AsfID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
            i.HasName("TasAsignmentSuperviceForemanDetail_I")
            .Parameter(p => p.AsfID, "AsfID")
            .Parameter(p => p.NtpID, "NtpID")
            )
            .Update(u => u.HasName("TasAsignmentSuperviceForemanDetail_U")
            .Parameter(p => p.AsfID, "AsfID")
            .Parameter(p => p.NtpID, "NtpID")
            )
            );
        }
    }
}
