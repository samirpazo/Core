using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecUserConfiguration : EntityTypeConfiguration<SecUser>
    {
        public SecUserConfiguration() : this("dbo") { }
        public SecUserConfiguration(string schema)
        {
            ToTable("SecUser", schema);
            HasKey(x => x.UsrID);
            Property(x => x.UsrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //    HasMany(e => e.SecUserOption).WithRequired(e => e.SecUser);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecUser_I")

                .Parameter(p => p.UsrName, "UsrName")
                .Parameter(p => p.UsrPassword, "UsrPassword")
                .Parameter(p => p.UsrPasswordChange, "UsrPasswordChange")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.ExpirationDate, "ExpirationDate")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.SignatureBase64, "SignatureBase64")

            )
            .Update(u =>
                u.HasName("dbo.SecUser_U")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.UsrName, "UsrName")
                .Parameter(p => p.UsrPassword, "UsrPassword")
                .Parameter(p => p.UsrPasswordChange, "UsrPasswordChange")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.UsrStatus, "UsrStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.ExpirationDate, "ExpirationDate")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.SignatureBase64, "SignatureBase64")
            ));
        }
    }
}
