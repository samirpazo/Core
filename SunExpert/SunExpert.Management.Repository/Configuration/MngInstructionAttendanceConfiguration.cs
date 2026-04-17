using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    internal sealed class MngInstructionAttendanceConfiguration : EntityTypeConfiguration<MngInstructionAttendance>
    {
        public MngInstructionAttendanceConfiguration() : this("dbo") { }
        public MngInstructionAttendanceConfiguration(string schema)
        {
            ToTable("MngInstructionAttendance", schema);
            HasKey(x => x.IasID);
            Property(x => x.IasID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngInstructionAttendance_I")
                .Parameter(p => p.InsID, "InsID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.CtrID, "CtrID")
                .Parameter(p => p.JrpID, "JrpID")
                .Parameter(p => p.IasScore, "IasScore")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            .Update(u =>
                u.HasName("dbo.MngInstructionAttendance_U")
                 .Parameter(p => p.IasID, "IasID")
                .Parameter(p => p.InsID, "InsID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.CtrID, "CtrID")
                .Parameter(p => p.JrpID, "JrpID")
                .Parameter(p => p.IasScore, "IasScore")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
