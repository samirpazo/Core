using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecOptionSpecialPermissionConfiguration : EntityTypeConfiguration<SecOptionSpecialPermission>
    {
        public SecOptionSpecialPermissionConfiguration() : this("dbo") { }
        public SecOptionSpecialPermissionConfiguration(string schema)
        {
            ToTable("SecOptionSpecialPermission", schema);
            HasKey(x => x.OspID);
            Property(x => x.OspID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //HasMany(e => e.SecUserOptionSpecialPermission).WithRequired(e => e.SecOptionSpecialPermission);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecOptionSpecialPermission_I")
                .Parameter(p => p.OptID, "OptID")
                .Parameter(p => p.OspPermission, "OspPermission")
                .Parameter(p => p.OspDescription, "OspDescription")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
            )
            .Update(u =>
                u.HasName("dbo.SecOptionSpecialPermission_U")
                .Parameter(p => p.OspID, "OspID")
                .Parameter(p => p.OspPermission, "OspPermission")
                .Parameter(p => p.OspDescription, "OspDescription")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.SecStatus, "SecStatus")
            ));
        }
    }
}
