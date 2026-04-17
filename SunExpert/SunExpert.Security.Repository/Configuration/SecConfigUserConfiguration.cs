using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecConfigUserConfiguration : EntityTypeConfiguration<SecConfigurationUser>
    {
        public SecConfigUserConfiguration() : this("dbo") { }
        public SecConfigUserConfiguration(string schema)
        {
            ToTable("SecUserConfiguration", schema);
            HasKey(x => x.CfgID);
            Property(x => x.CfgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //    HasMany(e => e.SecUserOption).WithRequired(e => e.SecUser);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecUserConfiguration_I")

                .Parameter(p => p.CfgDescription, "CfgDescription")
                .Parameter(p => p.CfgTheme, "CfgTheme")
                .Parameter(p => p.CfgToolbar, "CfgToolbar")
                .Parameter(p => p.CfgNavigation, "CfgNavigation")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
            )
            .Update(u =>
                u.HasName("dbo.SecUserConfiguration_U")
                .Parameter(p => p.CfgID, "CfgID")
                .Parameter(p => p.CfgDescription, "CfgDescription")
                .Parameter(p => p.CfgDescription, "CfgDescription")
                .Parameter(p => p.CfgTheme, "CfgTheme")
                .Parameter(p => p.CfgToolbar, "CfgToolbar")
                .Parameter(p => p.CfgNavigation, "CfgNavigation")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            ));
        }
    }
}
