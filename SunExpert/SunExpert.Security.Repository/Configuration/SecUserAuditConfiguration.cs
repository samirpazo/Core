using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecUserAuditConfiguration : EntityTypeConfiguration<SecUserAudit>
    {
        public SecUserAuditConfiguration() : this("dbo") { }
        public SecUserAuditConfiguration(string schema)
        {
            ToTable("SecUserAudit", schema);
            HasKey(x => x.UsaID);
            Property(x => x.UsaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecUserAudit_I")

                .Parameter(p => p.UsaLocalIP, "UsaLocalIP")
                .Parameter(p => p.UsaPublicIP, "UsaPublicIP")
                .Parameter(p => p.UsaHostName, "UsaHostName")
                .Parameter(p => p.UsrName, "UsrName")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.SecToken, "SecToken")
                .Parameter(p => p.TypeStatus, "TypeStatus")
                .Parameter(p => p.UsaLocalIPNew, "UsaLocalIPNew")
                .Parameter(p => p.UsaUsrWindowName, "UsaUsrWindowName")
                .Parameter(p => p.TypeLogin, "TypeLogin")
            ));
        }
    }
}
