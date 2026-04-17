using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecSAPConfiguration : EntityTypeConfiguration<SecSAP>
    {
        public SecSAPConfiguration() : this("dbo") { }
        public SecSAPConfiguration(string schema)
        {
            ToTable("SecSAP", schema);
            HasKey(x => x.UssID);
            Property(x => x.UssID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasMany(e => e.SecUserSAPs).WithRequired(e => e.SecSAP);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecSAP_I")
                 .Parameter(p => p.UssUserCode, "UssUserID")
                .Parameter(p => p.UssUserCode, "UssUserCode")
                .Parameter(p => p.UssPassword, "UssPassword")
                .Parameter(p => p.UssDatabase, "UssDatabase")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
            )
            .Update(u =>
                u.HasName("dbo.SecSAP_U")
                .Parameter(p => p.UssID, "UssID")
                .Parameter(p => p.UssUserCode, "UssUserCode")
                .Parameter(p => p.UssPassword, "UssPassword")
                .Parameter(p => p.UssDatabase, "UssDatabase")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            ));
        }
    }
}
