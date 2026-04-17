using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecUserOptionSpecialPermissionConfiguration : EntityTypeConfiguration<SecUserOptionSpecialPermission>
    {
        public SecUserOptionSpecialPermissionConfiguration() : this("dbo") { }
        public SecUserOptionSpecialPermissionConfiguration(string schema)
        {
            ToTable("SecUserOptionSpecialPermission", schema);
            HasKey(x => x.UosID);
            Property(x => x.UosID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("dbo.SecUserOptionSpecialPermission_I")
                     .Parameter(p => p.UsoID, "UsoID")
                     .Parameter(p => p.OspID, "OspID")
                     .Parameter(p => p.UsrCreateID, "UsrCreateID")
                 )
                 .Update(u =>
                     u.HasName("dbo.SecUserOptionSpecialPermission_U")
                     .Parameter(p => p.UosID, "UosID")
                     .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                     .Parameter(p => p.SecStatus, "SecStatus")
                 ));
        }
    }
}
