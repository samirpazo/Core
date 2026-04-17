using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    internal sealed class MngInstructionInstructorConfiguration : EntityTypeConfiguration<MngInstructionInstructor>
    {
        public MngInstructionInstructorConfiguration() : this("dbo") { }
        public MngInstructionInstructorConfiguration(string schema)
        {
            ToTable("MngInstructionInstructor", schema);
            HasKey(x => x.IinID);
            Property(x => x.IinID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngInstructionInstructor_I")
                .Parameter(p => p.InsID, "InsID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.JrpID, "JrpID")
                .Parameter(p => p.IinDuration, "IinDuration")
                .Parameter(p => p.IsbID, "IsbID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.MngInstructionInstructor_U")
                .Parameter(p => p.IinID, "IinID")
                .Parameter(p => p.InsID, "InsID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.JrpID, "JrpID")
                .Parameter(p => p.IinDuration, "IinDuration")
                .Parameter(p => p.IsbID, "IsbID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }

    }
}
