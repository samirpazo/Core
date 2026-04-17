using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecUserOptionConfiguration : EntityTypeConfiguration<SecUserOption>
    {
        public SecUserOptionConfiguration() : this("dbo") { }
        public SecUserOptionConfiguration(string schema)
        {
            ToTable("SecUserOption", schema);
            HasKey(x => x.UsoID);
            Property(x => x.UsoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasMany(e => e.SecUserOptionArea).WithRequired(e => e.SecUserOption);
            HasMany(e => e.SecUserOptionLevel).WithRequired(e => e.SecUserOption);
            HasMany(e => e.SecUserOptionPayroll).WithRequired(e => e.SecUserOption);
            HasMany(e => e.SecUserOptionSpecialPermission).WithRequired(e => e.SecUserOption);
            HasMany(e => e.SecUserOptionTransaction).WithRequired(e => e.SecUserOption);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("dbo.SecUserOption_I")
                     .Parameter(p => p.UsrID, "UsrID")
                     .Parameter(p => p.OptID, "OptID")
                     .Parameter(p => p.UsrCreateID, "UsrCreateID")
                 )
                 .Update(u =>
                     u.HasName("dbo.SecUserOption_U")
                     .Parameter(p => p.UsoID, "UsoID")
                     .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                     .Parameter(p => p.SecStatus, "SecStatus")
                 ));
        }
    }
}
