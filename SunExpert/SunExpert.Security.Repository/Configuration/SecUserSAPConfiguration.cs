using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecUserSAPConfiguration : EntityTypeConfiguration<SecUserSAP>
    {
        public SecUserSAPConfiguration() : this("dbo") { }
        public SecUserSAPConfiguration(string schema)
        {
            ToTable("SecUserSAP", schema);

            HasKey(x => x.UssID).HasKey(x => x.UsrID);
            Property(x => x.UssID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.UsrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            //    HasMany(e => e.SecSAPOption).WithRequired(e => e.SecSAP);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecUserSAP_I")

                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.UssID, "UssID")
                .Parameter(p => p.UssIsDefault, "UssIsDefault")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
            )
            .Update(u =>
                u.HasName("dbo.SecUserSAP_U")
                 .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.UssID, "UssID")
                .Parameter(p => p.UssIsDefault, "UssIsDefault")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            ));
        }
    }
}
