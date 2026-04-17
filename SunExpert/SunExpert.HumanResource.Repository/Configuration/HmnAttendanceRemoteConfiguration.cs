using SunExpert.HumanResource.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository.Configuration
{
    internal sealed class HmnAttendanceRemoteConfiguration : EntityTypeConfiguration<HmnAttendanceRemote>
    {
        public HmnAttendanceRemoteConfiguration() : this("dbo") { }
        public HmnAttendanceRemoteConfiguration(string schema)
        {
            ToTable("HmnAttendanceRemote", schema);
            HasKey(x => x.TdrID);
            Property(x => x.TdrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnAttendanceRemote_I"))
             .Update(u =>
                u.HasName("dbo.HmnAttendanceRemote_U"))
            );
        }
    }
}
