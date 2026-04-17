using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    public class GenSystemConfiguration : EntityTypeConfiguration<GenSystem>
    {
        public GenSystemConfiguration() : this("dbo") { }
        public GenSystemConfiguration(string schema)
        {
            ToTable("GenSystem", schema);
            HasKey(x => x.SysID);
            Property(x => x.SysID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenSystem_I")
                .Parameter(p => p.SysCode, "SysCode")
                .Parameter(p => p.SysName, "SysName")
                .Parameter(p => p.ZncID, "ZncID")
                .Parameter(p => p.SysStatus, "SysStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenSystem_U")
                 .Parameter(p => p.SysID, "SysID")
                     .Parameter(p => p.SysCode, "SysCode")
                .Parameter(p => p.SysName, "SysName")
                .Parameter(p => p.ZncID, "ZncID")
                .Parameter(p => p.SysStatus, "SysStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}

