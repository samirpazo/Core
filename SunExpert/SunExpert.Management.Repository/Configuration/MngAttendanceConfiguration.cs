using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    internal sealed class MngAttendanceConfiguration : EntityTypeConfiguration<MngAttendance>
    {
        public MngAttendanceConfiguration() : this("dbo") { }
        public MngAttendanceConfiguration(string schema)
        {
            ToTable("MngAttendance", schema);
            HasKey(x => x.AttID);
            Property(x => x.AttID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngAttendance_I")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.AtdID, "AtdID")
                .Parameter(p => p.TypeAttendance, "TypeAttendance")
                .Parameter(p => p.AttTime, "AttTime")
                .Parameter(p => p.UsrCreateID, "UsrCreateID"))


            .Update(u =>
                u.HasName("dbo.MngAttendance_U")
                .Parameter(p => p.AttID, "AttID")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.AtdID, "AtdID")
                .Parameter(p => p.TypeAttendance, "TypeAttendance")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
